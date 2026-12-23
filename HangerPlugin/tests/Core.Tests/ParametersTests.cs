namespace HangerPlugin.Core.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using NUnit.Framework;

    [TestFixture]
    public class ParametersTests
    {
        private const double Delta = 1e-9;

        private static readonly ParameterType[] _allTypes =
        {
            ParameterType.CenterDistance,
            ParameterType.SlotWidth,
            ParameterType.BaseThickness,
            ParameterType.FrameHoleDiameter,
            ParameterType.DerailleurHoleDiameter,
            ParameterType.HangerLength,
            ParameterType.ChamferSize
        };

        [Test]
        public void Constants_HaveValuesFromSpecification()
        {
            Assert.That(Parameters.P2, Is.EqualTo(8.0));
            Assert.That(Parameters.SlotAngle, Is.EqualTo(20.0));
            Assert.That(Parameters.MinWall, Is.EqualTo(3.0));
            Assert.That(Parameters.SlotDistanceFromD1, Is.EqualTo(17.5));
            Assert.That(Parameters.SlotLengthRatio, Is.EqualTo(0.8));
            Assert.That(Parameters.ThinPartRatio, Is.EqualTo(0.5));
        }

        [TestCase(ParameterType.CenterDistance, "P1", 20, 60, 45)]
        [TestCase(ParameterType.SlotWidth, "P3", 5, 12, 11)]
        [TestCase(ParameterType.BaseThickness, "P4", 3, 10, 8)]
        [TestCase(ParameterType.FrameHoleDiameter, "d1", 8, 12, 12)]
        [TestCase(ParameterType.DerailleurHoleDiameter, "d2", 8, 14, 10)]
        [TestCase(ParameterType.HangerLength, "L", 25, 65, 65)]
        [TestCase(ParameterType.ChamferSize, "C", 0.5, 1.5, 1)]
        public void Constructor_CreatesParameterWithDefaults(
            ParameterType type,
            string name,
            double min,
            double max,
            double value)
        {
            var parameters = new Parameters();

            Parameter parameter = parameters.GetParameter(type);

            Assert.That(parameter.Name, Is.EqualTo(name));
            Assert.That(parameter.MinValue, Is.EqualTo(min));
            Assert.That(parameter.MaxValue, Is.EqualTo(max));
            Assert.That(parameter.Value, Is.EqualTo(value));
        }

        [Test]
        public void GetParameter_UnknownType_ThrowsKeyNotFoundException()
        {
            var parameters = new Parameters();

            Assert.Throws<KeyNotFoundException>(
                () => parameters.GetParameter((ParameterType)99));
        }

        [Test]
        public void SetValue_ValueInsideRange_ChangesParameter()
        {
            var parameters = new Parameters();

            parameters.SetValue(ParameterType.CenterDistance, 30);

            Parameter parameter = parameters.GetParameter(ParameterType.CenterDistance);
            Assert.That(parameter.Value, Is.EqualTo(30));
        }

        [Test]
        public void SetValue_ValueOutsideRange_ThrowsAndKeepsOldValue()
        {
            var parameters = new Parameters();

            Assert.Throws<ArgumentOutOfRangeException>(
                () => parameters.SetValue(ParameterType.CenterDistance, 61));

            Parameter parameter = parameters.GetParameter(ParameterType.CenterDistance);
            Assert.That(parameter.Value, Is.EqualTo(45));
        }

        [Test]
        public void DerivedProperties_DefaultValues_AreCalculatedByFormulas()
        {
            var parameters = new Parameters();

            Assert.That(parameters.P5, Is.EqualTo(4.0).Within(Delta));
            Assert.That(parameters.SlotStartY, Is.EqualTo(27.5).Within(Delta));
            Assert.That(parameters.SlotLength, Is.EqualTo(36.0).Within(Delta));
        }

        [Test]
        public void DerivedProperties_ChangedValues_FollowParameters()
        {
            var parameters = new Parameters();
            parameters.SetValue(ParameterType.BaseThickness, 5);
            parameters.SetValue(ParameterType.CenterDistance, 30);

            Assert.That(parameters.P5, Is.EqualTo(2.5).Within(Delta));
            Assert.That(parameters.SlotStartY, Is.EqualTo(12.5).Within(Delta));
            Assert.That(parameters.SlotLength, Is.EqualTo(24.0).Within(Delta));
        }

        [Test]
        public void Validate_DefaultValues_ReturnsNoErrors()
        {
            var parameters = new Parameters();

            Assert.That(parameters.Validate(), Is.Empty);
        }

        [Test]
        public void Validate_MinimumLength_IsAcceptedWithoutRoundingErrors()
        {
            Parameters parameters = CreateWideRangeParameters();
            parameters.SetValue(ParameterType.CenterDistance, 43.3);
            parameters.SetValue(ParameterType.FrameHoleDiameter, 10.1);
            parameters.SetValue(ParameterType.DerailleurHoleDiameter, 9.7);
            parameters.SetValue(ParameterType.HangerLength, 43.3 + 9.9 + 6);

            Assert.That(parameters.Validate(), Is.Empty);
        }

        [Test]
        public void Validate_LengthTooSmall_ReturnsLengthError()
        {
            var parameters = new Parameters();
            parameters.SetValue(ParameterType.CenterDistance, 60);
            parameters.SetValue(ParameterType.FrameHoleDiameter, 12);
            parameters.SetValue(ParameterType.DerailleurHoleDiameter, 14);

            List<string> errors = parameters.Validate();

            Assert.That(errors.Count, Is.EqualTo(1));
            Assert.That(
                errors[0],
                Is.EqualTo("L = 65,0 мм меньше допустимого значения 79,0 мм: "
                    + "L ≥ P1 + (d1 + d2) / 2 + 2·c."));
        }

        [Test]
        public void Validate_HolesTooClose_ReturnsBridgeError()
        {
            Parameters parameters = CreateWideRangeParameters();
            parameters.SetValue(ParameterType.CenterDistance, 10);
            parameters.SetValue(ParameterType.FrameHoleDiameter, 12);
            parameters.SetValue(ParameterType.DerailleurHoleDiameter, 14);

            List<string> errors = parameters.Validate();

            CollectionAssert.Contains(
                errors,
                "Расстояние между краями отверстий d1 и d2 меньше 3,0 мм.");
        }

        [Test]
        public void Validate_SlotTooCloseToFrameHole_ReturnsSlotError()
        {
            Parameters parameters = CreateWideRangeParameters();
            parameters.SetValue(ParameterType.SlotWidth, 20);
            parameters.SetValue(ParameterType.FrameHoleDiameter, 12);

            List<string> errors = parameters.Validate();

            CollectionAssert.Contains(
                errors,
                "Между пазом и отверстием d1 недостаточно материала: "
                + "зазор 1,5 мм, требуется не менее 3,0 мм.");
        }

        [Test]
        public void Validate_SlotTooCloseToDerailleurHole_ReturnsSlotError()
        {
            var parameters = new Parameters();
            parameters.SetValue(ParameterType.CenterDistance, 25);
            parameters.SetValue(ParameterType.SlotWidth, 12);
            parameters.SetValue(ParameterType.FrameHoleDiameter, 10);
            parameters.SetValue(ParameterType.DerailleurHoleDiameter, 14);
            parameters.SetValue(ParameterType.HangerLength, 40);

            List<string> errors = parameters.Validate();

            Assert.That(errors.Count, Is.EqualTo(2));
            Assert.That(
                errors[0],
                Is.EqualTo("L = 40,0 мм меньше допустимого значения 43,0 мм: "
                    + "L ≥ P1 + (d1 + d2) / 2 + 2·c."));
            Assert.That(
                errors[1],
                Is.EqualTo("Между пазом и отверстием d2 недостаточно материала: "
                    + "зазор \u22122,9 мм, требуется не менее 3,0 мм."));
        }

        [Test]
        public void Validate_SeveralViolations_ReturnsAllErrorsInOrder()
        {
            Parameters parameters = CreateWideRangeParameters();
            parameters.SetValue(ParameterType.CenterDistance, 10);
            parameters.SetValue(ParameterType.SlotWidth, 20);
            parameters.SetValue(ParameterType.FrameHoleDiameter, 12);
            parameters.SetValue(ParameterType.DerailleurHoleDiameter, 14);
            parameters.SetValue(ParameterType.HangerLength, 20);

            List<string> errors = parameters.Validate();

            Assert.That(errors.Count, Is.EqualTo(4));
            StringAssert.StartsWith("L = ", errors[0]);
            StringAssert.StartsWith("Расстояние между краями", errors[1]);
            StringAssert.StartsWith("Между пазом и отверстием d1", errors[2]);
            StringAssert.StartsWith("Между пазом и отверстием d2", errors[3]);
        }

        [Test]
        public void Validate_AllCombinationsOfRangeLimits_ErrorsMatchFormulas()
        {
            var parameters = new Parameters();
            foreach (double centerDistance in new[] { 20.0, 43.5, 60.0 })
            {
                foreach (double length in new[] { 25.0, 45.0, 65.0 })
                {
                    parameters.SetValue(ParameterType.CenterDistance, centerDistance);
                    parameters.SetValue(ParameterType.HangerLength, length);

                    bool lengthIsEnough = length >= centerDistance + 11 + 6 - Delta;

                    Assert.That(
                        parameters.Validate().Exists(error => error.StartsWith("L = ")),
                        Is.EqualTo(!lengthIsEnough));
                }
            }
        }

        [Test]
        public void AllParameterTypes_AreAvailableInCollection()
        {
            var parameters = new Parameters();

            foreach (ParameterType type in _allTypes)
            {
                Assert.That(parameters.GetParameter(type), Is.Not.Null);
            }
        }

        [Test]
        public void Constructor_OptionsAreDisabled_ThreadIsM10()
        {
            var parameters = new Parameters();

            Assert.That(parameters.HasThread, Is.False);
            Assert.That(parameters.HasChamfers, Is.False);
            Assert.That(parameters.Thread, Is.SameAs(ThreadStandard.M10));
        }

        [Test]
        public void Thread_SetNull_ThrowsArgumentNullException()
        {
            var parameters = new Parameters();

            Assert.Throws<ArgumentNullException>(() => parameters.Thread = null);
            Assert.That(parameters.Thread, Is.SameAs(ThreadStandard.M10));
        }

        [Test]
        public void DerailleurDiameter_DependsOnThreadOption()
        {
            var parameters = new Parameters();
            parameters.SetValue(ParameterType.DerailleurHoleDiameter, 9);
            parameters.Thread = ThreadStandard.M12;

            Assert.That(parameters.DerailleurDiameter, Is.EqualTo(9));

            parameters.HasThread = true;

            Assert.That(parameters.DerailleurDiameter, Is.EqualTo(12));
        }

        [Test]
        public void Validate_ThreadEnabled_UsesThreadDiameter()
        {
            var parameters = new Parameters();
            parameters.SetValue(ParameterType.CenterDistance, 47);
            parameters.HasThread = true;
            parameters.Thread = ThreadStandard.M14;

            List<string> errors = parameters.Validate();

            Assert.That(errors.Count, Is.EqualTo(1));
            StringAssert.StartsWith("L = ", errors[0]);
        }

        [TestCase(3, 0.5)]
        [TestCase(4, 0.6)]
        [TestCase(6, 1.0)]
        [TestCase(8, 1.3)]
        [TestCase(9, 1.5)]
        [TestCase(10, 1.5)]
        public void MaxChamferSize_DependsOnBaseThickness(double thickness, double expected)
        {
            var parameters = new Parameters();
            parameters.SetValue(ParameterType.BaseThickness, thickness);

            Assert.That(parameters.MaxChamferSize, Is.EqualTo(expected).Within(Delta));
        }

        [Test]
        public void Validate_ChamferTooLarge_ReturnsErrorOnlyWhenEnabled()
        {
            var parameters = new Parameters();
            parameters.SetValue(ParameterType.ChamferSize, 1.5);

            Assert.That(parameters.Validate(), Is.Empty);

            parameters.HasChamfers = true;

            Assert.That(
                parameters.Validate(),
                Is.EqualTo(new[] { "Фаска C = 1,5 мм больше допустимой 1,3 мм: C ≤ P5 / 3." }));
        }

        [Test]
        public void Validate_ChamferAtLimit_ReturnsNoErrors()
        {
            var parameters = new Parameters();
            parameters.HasChamfers = true;
            parameters.SetValue(ParameterType.ChamferSize, 1.3);

            Assert.That(parameters.Validate(), Is.Empty);
        }

        private static Parameters CreateWideRangeParameters()
        {
            var parameters = new Parameters();
            var field = typeof(Parameters).GetField(
                "_parameters",
                BindingFlags.NonPublic | BindingFlags.Instance);
            var dictionary = (Dictionary<ParameterType, Parameter>)field.GetValue(parameters);
            foreach (ParameterType type in _allTypes)
            {
                Parameter original = dictionary[type];
                dictionary[type] = new Parameter(original.Name, 0, 1000, original.Value);
            }

            return parameters;
        }
    }
}
