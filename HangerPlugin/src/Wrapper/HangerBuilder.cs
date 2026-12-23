namespace HangerPlugin.Wrapper
{
    using System;
    using System.Collections.Generic;
    using HangerPlugin.Core;
    using PlanarSketch = Inventor.PlanarSketch;
    using Point2d = Inventor.Point2d;

    /// <summary>
    /// Строит модель «Держатель заднего переключателя» по параметрам.
    /// </summary>
    public class HangerBuilder
    {
        private const int XyPlaneIndex = 3;

        private const double TrimBandHeight = 30.0;

        private const double TrimBandHalfWidth = 60.0;

        private readonly InventorWrapper _wrapper;

        /// <summary>
        /// Создаёт построитель и обёртку Inventor API.
        /// </summary>
        public HangerBuilder()
        {
            _wrapper = new InventorWrapper();
        }

        /// <summary>
        /// Проверяет параметры, подключает Inventor, создаёт деталь и строит модель.
        /// </summary>
        /// <param name="parameters">Параметры модели.</param>
        /// <exception cref="ArgumentException">Параметры не прошли проверку.</exception>
        /// <exception cref="InvalidOperationException">
        /// Подключиться к Inventor не удалось.
        /// </exception>
        public void Build(Parameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            List<string> errors = parameters.Validate();
            if (errors.Count > 0)
            {
                throw new ArgumentException(
                    string.Join(Environment.NewLine, errors),
                    nameof(parameters));
            }

            _wrapper.OpenInventor();
            _wrapper.CreatePart();
            BuildBase(parameters);
            BuildThickPart(parameters);
            CutHoles(parameters);
            CutSlot(parameters);
            if (parameters.HasChamfers)
            {
                ChamferHoles(parameters);
            }

            _wrapper.FitView();
        }

        private Point2d CreatePoint(Vec vector)
        {
            return _wrapper.CreatePoint(vector.X, vector.Y);
        }

        private void DrawOutline(PlanarSketch sketch, Outline outline)
        {
            foreach (Segment segment in outline.Segments)
            {
                switch (segment.Kind)
                {
                    case SegmentKind.Line:
                        _wrapper.DrawLine(
                            sketch,
                            CreatePoint(segment.Start),
                            CreatePoint(segment.End));
                        break;
                    case SegmentKind.Arc:
                        Vec first = segment.CounterClockwise ? segment.Start : segment.End;
                        Vec second = segment.CounterClockwise ? segment.End : segment.Start;
                        _wrapper.DrawArc(
                            sketch,
                            CreatePoint(segment.Center),
                            CreatePoint(first),
                            CreatePoint(second));
                        break;
                    default:
                        _wrapper.DrawCircle(sketch, CreatePoint(segment.Center), segment.Radius);
                        break;
                }
            }
        }

        private void BuildBase(Parameters parameters)
        {
            PartGeometry geometry = HangerGeometry.Create(parameters);
            foreach (Outline outline in geometry.BaseOutlines)
            {
                PlanarSketch sketch = _wrapper.CreateSketch(XyPlaneIndex);
                DrawOutline(sketch, outline);
                _wrapper.Extrude(sketch, parameters.P5);
            }
        }

        private void BuildThickPart(Parameters parameters)
        {
            PartGeometry geometry = HangerGeometry.Create(parameters);
            double thickness = parameters.GetParameter(ParameterType.BaseThickness).Value;
            foreach (Outline outline in geometry.ThickOutlines)
            {
                PlanarSketch sketch = _wrapper.CreateSketch(XyPlaneIndex);
                DrawOutline(sketch, outline);
                _wrapper.Extrude(sketch, thickness);
            }

            if (geometry.TrimY.HasValue)
            {
                TrimBottom(geometry.TrimY.Value);
            }
        }

        private void TrimBottom(double trimY)
        {
            double bottom = trimY - TrimBandHeight;
            Point2d leftTop = _wrapper.CreatePoint(-TrimBandHalfWidth, trimY);
            Point2d rightTop = _wrapper.CreatePoint(TrimBandHalfWidth, trimY);
            Point2d rightBottom = _wrapper.CreatePoint(TrimBandHalfWidth, bottom);
            Point2d leftBottom = _wrapper.CreatePoint(-TrimBandHalfWidth, bottom);
            PlanarSketch sketch = _wrapper.CreateSketch(XyPlaneIndex);

            _wrapper.DrawLine(sketch, leftTop, rightTop);
            _wrapper.DrawLine(sketch, rightTop, rightBottom);
            _wrapper.DrawLine(sketch, rightBottom, leftBottom);
            _wrapper.DrawLine(sketch, leftBottom, leftTop);
            _wrapper.CutThroughAll(sketch);
        }

        private void CutHoles(Parameters parameters)
        {
            double centerDistance = parameters.GetParameter(ParameterType.CenterDistance).Value;
            double frameHole = parameters.GetParameter(ParameterType.FrameHoleDiameter).Value;
            PlanarSketch sketch = _wrapper.CreateSketch(XyPlaneIndex);

            _wrapper.DrawCircle(
                sketch,
                _wrapper.CreatePoint(HangerGeometry.FrameHoleX, centerDistance),
                frameHole / 2);
            if (!parameters.HasThread)
            {
                _wrapper.DrawCircle(
                    sketch,
                    _wrapper.CreatePoint(0, 0),
                    parameters.DerailleurDiameter / 2);
            }

            _wrapper.CutThroughAll(sketch);
            if (parameters.HasThread)
            {
                CutThreadedHole(parameters.Thread);
            }
        }

        private void CutThreadedHole(ThreadStandard thread)
        {
            PlanarSketch sketch = _wrapper.CreateSketch(XyPlaneIndex);
            _wrapper.CreateThreadedHole(
                sketch,
                _wrapper.CreatePoint(0, 0),
                thread.Designation);
        }

        private void ChamferHoles(Parameters parameters)
        {
            double centerDistance = parameters.GetParameter(ParameterType.CenterDistance).Value;
            double frameHole = parameters.GetParameter(ParameterType.FrameHoleDiameter).Value;
            double size = parameters.GetParameter(ParameterType.ChamferSize).Value;
            var edges = _wrapper.CreateEdgeCollection();

            _wrapper.AddHoleEdges(
                edges,
                _wrapper.CreatePoint(HangerGeometry.FrameHoleX, centerDistance),
                frameHole / 2);
            _wrapper.AddHoleEdges(
                edges,
                _wrapper.CreatePoint(0, 0),
                parameters.DerailleurDiameter / 2);
            _wrapper.Chamfer(edges, size);
        }

        private void CutSlot(Parameters parameters)
        {
            PartGeometry geometry = HangerGeometry.Create(parameters);
            PlanarSketch sketch = _wrapper.CreateSketch(XyPlaneIndex);
            DrawOutline(sketch, geometry.SlotCut);
            _wrapper.CutThroughAll(sketch);
        }
    }
}
