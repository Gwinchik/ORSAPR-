namespace HangerPlugin.Core.Tests
{
    using System;
    using NUnit.Framework;

    [TestFixture]
    public class ParameterTests
    {
        [Test]
        public void Constructor_ValidArguments_SetsAllProperties()
        {
            var parameter = new Parameter("P1", 20, 60, 43.5);

            Assert.That(parameter.Name, Is.EqualTo("P1"));
            Assert.That(parameter.MinValue, Is.EqualTo(20));
            Assert.That(parameter.MaxValue, Is.EqualTo(60));
            Assert.That(parameter.Value, Is.EqualTo(43.5));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Constructor_EmptyName_ThrowsArgumentException(string name)
        {
            Assert.Throws<ArgumentException>(() => new Parameter(name, 1, 10, 5));
        }

        [Test]
        public void Constructor_MinGreaterThanMax_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new Parameter("P1", 10, 1, 5));
        }

        [TestCase(0.9)]
        [TestCase(10.1)]
        public void Constructor_DefaultValueOutOfRange_ThrowsArgumentOutOfRangeException(
            double value)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Parameter("P1", 1, 10, value));
        }

        [TestCase(1)]
        [TestCase(5.5)]
        [TestCase(10)]
        public void Value_SetInsideRange_ChangesValue(double value)
        {
            var parameter = new Parameter("P1", 1, 10, 3);

            parameter.Value = value;

            Assert.That(parameter.Value, Is.EqualTo(value));
        }

        [TestCase(0.99)]
        [TestCase(10.01)]
        [TestCase(double.NaN)]
        [TestCase(double.PositiveInfinity)]
        [TestCase(double.NegativeInfinity)]
        public void Value_SetOutsideRange_ThrowsAndKeepsOldValue(double value)
        {
            var parameter = new Parameter("P1", 1, 10, 3);

            Assert.Throws<ArgumentOutOfRangeException>(() => parameter.Value = value);

            Assert.That(parameter.Value, Is.EqualTo(3));
        }

        [Test]
        public void Value_SetOutsideRange_MessageContainsNameAndRange()
        {
            var parameter = new Parameter("P1", 20, 60, 43.5);

            var exception = Assert.Throws<ArgumentOutOfRangeException>(
                () => parameter.Value = 100);

            StringAssert.Contains("«P1»", exception.Message);
            StringAssert.Contains("от 20 до 60 мм", exception.Message);
        }
    }
}
