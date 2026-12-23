namespace HangerPlugin.Wrapper
{
    using System;
    using System.Runtime.InteropServices;
    using Inventor;

    /// <summary>
    /// Обёртка над Inventor API: все обращения к САПР выполняются только здесь.
    /// Размеры принимаются в миллиметрах и переводятся в сантиметры, как требует API.
    /// </summary>
    public class InventorWrapper
    {
        private const string ProgId = "Inventor.Application";

        private const string ConnectionErrorMessage =
            "Не удалось подключиться к Autodesk Inventor. Проверьте, что программа установлена.";

        private const double MillimetersInCentimeter = 10.0;

        private const double PointTolerance = 1e-6;

        private const string ThreadType = "ISO Metric profile";

        private const string ThreadClass = "6H";

        // Допуск сравнения геометрии кромок, см (0,01 мм).
        private const double EdgeTolerance = 1e-3;

        private Application _application;

        private PartDocument _partDocument;

        private PartComponentDefinition _definition;

        /// <summary>
        /// Подключается к запущенному Inventor либо запускает новый экземпляр
        /// и делает его окно видимым.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Подключиться к Inventor не удалось.
        /// </exception>
        public void OpenInventor()
        {
            try
            {
                _application = GetRunningApplication() ?? StartApplication();
                _application.Visible = true;
            }
            catch (Exception exception) when (!(exception is InvalidOperationException))
            {
                throw new InvalidOperationException(ConnectionErrorMessage, exception);
            }
        }

        /// <summary>
        /// Создаёт документ детали по шаблону по умолчанию.
        /// </summary>
        public void CreatePart()
        {
            string template = _application.FileManager.GetTemplateFile(
                DocumentTypeEnum.kPartDocumentObject);
            _partDocument = (PartDocument)_application.Documents.Add(
                DocumentTypeEnum.kPartDocumentObject,
                template,
                true);
            _definition = _partDocument.ComponentDefinition;
        }

        /// <summary>
        /// Создаёт эскиз на рабочей плоскости с заданным номером.
        /// </summary>
        /// <param name="planeIndex">Номер рабочей плоскости (1 – YZ, 2 – XZ, 3 – XY).</param>
        /// <returns>Созданный эскиз.</returns>
        public PlanarSketch CreateSketch(int planeIndex)
        {
            return _definition.Sketches.Add(_definition.WorkPlanes[planeIndex], false);
        }

        /// <summary>
        /// Создаёт точку эскиза.
        /// </summary>
        /// <param name="x">Координата X, мм.</param>
        /// <param name="y">Координата Y, мм.</param>
        /// <returns>Точка в сантиметрах.</returns>
        public Point2d CreatePoint(double x, double y)
        {
            return _application.TransientGeometry.CreatePoint2d(
                x / MillimetersInCentimeter,
                y / MillimetersInCentimeter);
        }

        /// <summary>
        /// Строит окружность.
        /// </summary>
        /// <param name="sketch">Эскиз.</param>
        /// <param name="center">Центр окружности.</param>
        /// <param name="radius">Радиус, мм.</param>
        public void DrawCircle(PlanarSketch sketch, Point2d center, double radius)
        {
            sketch.SketchCircles.AddByCenterRadius(center, radius / MillimetersInCentimeter);
        }

        /// <summary>
        /// Строит отрезок. Концы, совпадающие с уже существующими точками эскиза,
        /// подключаются к ним, чтобы контур был замкнутым.
        /// </summary>
        /// <param name="sketch">Эскиз.</param>
        /// <param name="start">Начало отрезка.</param>
        /// <param name="end">Конец отрезка.</param>
        public void DrawLine(PlanarSketch sketch, Point2d start, Point2d end)
        {
            sketch.SketchLines.AddByTwoPoints(
                FindPoint(sketch, start),
                FindPoint(sketch, end));
        }

        /// <summary>
        /// Строит дугу от начальной точки к конечной против часовой стрелки.
        /// </summary>
        /// <param name="sketch">Эскиз.</param>
        /// <param name="center">Центр дуги.</param>
        /// <param name="start">Начальная точка.</param>
        /// <param name="end">Конечная точка.</param>
        public void DrawArc(PlanarSketch sketch, Point2d center, Point2d start, Point2d end)
        {
            sketch.SketchArcs.AddByCenterStartEndPoint(
                FindPoint(sketch, center),
                FindPoint(sketch, start),
                FindPoint(sketch, end));
        }

        /// <summary>
        /// Выдавливает профиль эскиза на заданную глубину (операция объединения).
        /// </summary>
        /// <param name="sketch">Эскиз.</param>
        /// <param name="depth">Глубина выдавливания, мм.</param>
        public void Extrude(PlanarSketch sketch, double depth)
        {
            ExtrudeFeatures features = _definition.Features.ExtrudeFeatures;
            ExtrudeDefinition extrudeDefinition = features.CreateExtrudeDefinition(
                sketch.Profiles.AddForSolid(),
                PartFeatureOperationEnum.kJoinOperation);
            extrudeDefinition.SetDistanceExtent(
                depth / MillimetersInCentimeter,
                PartFeatureExtentDirectionEnum.kPositiveExtentDirection);
            features.Add(extrudeDefinition);
        }

        /// <summary>
        /// Вырезает профиль эскиза на всю толщину детали.
        /// </summary>
        /// <param name="sketch">Эскиз.</param>
        public void CutThroughAll(PlanarSketch sketch)
        {
            ExtrudeFeatures features = _definition.Features.ExtrudeFeatures;
            ExtrudeDefinition extrudeDefinition = features.CreateExtrudeDefinition(
                sketch.Profiles.AddForSolid(),
                PartFeatureOperationEnum.kCutOperation);
            extrudeDefinition.SetThroughAllExtent(
                PartFeatureExtentDirectionEnum.kSymmetricExtentDirection);
            features.Add(extrudeDefinition);
        }

        /// <summary>
        /// Создаёт сквозное резьбовое отверстие (правая резьба на всю толщину).
        /// Диаметр отверстия Inventor берёт из таблицы резьб.
        /// </summary>
        /// <param name="sketch">Пустой эскиз.</param>
        /// <param name="center">Центр отверстия.</param>
        /// <param name="designation">Обозначение резьбы, например M10x1.</param>
        public void CreateThreadedHole(PlanarSketch sketch, Point2d center, string designation)
        {
            HoleFeatures features = _definition.Features.HoleFeatures;
            ObjectCollection centers = _application.TransientObjects.CreateObjectCollection();
            centers.Add(sketch.SketchPoints.Add(center, true));
            SketchHolePlacementDefinition placement =
                features.CreateSketchPlacementDefinition(centers);
            HoleTapInfo tapInfo = features.CreateTapInfo(
                true,
                ThreadType,
                designation,
                ThreadClass,
                true);
            features.AddDrilledByThroughAllExtent(
                placement,
                tapInfo,
                PartFeatureExtentDirectionEnum.kNegativeExtentDirection);
        }

        /// <summary>
        /// Создаёт пустую коллекцию кромок.
        /// </summary>
        /// <returns>Коллекция кромок.</returns>
        public EdgeCollection CreateEdgeCollection()
        {
            return _application.TransientObjects.CreateEdgeCollection();
        }

        /// <summary>
        /// Добавляет в коллекцию круговые кромки отверстия: кромки с заданным центром
        /// в плане и радиусом не больше указанного.
        /// </summary>
        /// <param name="edges">Коллекция кромок.</param>
        /// <param name="center">Центр отверстия.</param>
        /// <param name="maxRadius">Номинальный радиус отверстия, мм.</param>
        /// <exception cref="InvalidOperationException">Кромки не найдены.</exception>
        public void AddHoleEdges(EdgeCollection edges, Point2d center, double maxRadius)
        {
            double limit = (maxRadius / MillimetersInCentimeter) + EdgeTolerance;
            int found = 0;
            foreach (SurfaceBody body in _definition.SurfaceBodies)
            {
                foreach (Edge edge in body.Edges)
                {
                    if (IsHoleEdge(edge, center, limit))
                    {
                        edges.Add(edge);
                        found++;
                    }
                }
            }

            if (found == 0)
            {
                throw new InvalidOperationException(
                    "Не найдены кромки отверстия для построения фаски.");
            }
        }

        /// <summary>
        /// Снимает фаски с равными катетами на кромках.
        /// </summary>
        /// <param name="edges">Кромки.</param>
        /// <param name="size">Катет фаски, мм.</param>
        public void Chamfer(EdgeCollection edges, double size)
        {
            _definition.Features.ChamferFeatures.AddUsingDistance(
                edges,
                size / MillimetersInCentimeter,
                false);
        }

        /// <summary>
        /// Обновляет документ и масштабирует вид модели по размерам окна.
        /// </summary>
        public void FitView()
        {
            _partDocument.Update();
            _application.ActiveView.Fit();
        }

        [DllImport("ole32.dll", CharSet = CharSet.Unicode)]
        private static extern int CLSIDFromProgID(string progId, out Guid classId);

        [DllImport("oleaut32.dll")]
        private static extern int GetActiveObject(
            ref Guid classId,
            IntPtr reserved,
            [MarshalAs(UnmanagedType.IUnknown)] out object instance);

        private static bool IsHoleEdge(Edge edge, Point2d center, double maxRadius)
        {
            Point edgeCenter;
            double radius;
            if (edge.GeometryType == CurveTypeEnum.kCircleCurve)
            {
                var circle = (Circle)edge.Geometry;
                edgeCenter = circle.Center;
                radius = circle.Radius;
            }
            else if (edge.GeometryType == CurveTypeEnum.kCircularArcCurve)
            {
                var arc = (Arc3d)edge.Geometry;
                edgeCenter = arc.Center;
                radius = arc.Radius;
            }
            else
            {
                return false;
            }

            return Math.Abs(edgeCenter.X - center.X) < EdgeTolerance
                && Math.Abs(edgeCenter.Y - center.Y) < EdgeTolerance
                && radius <= maxRadius;
        }

        private static Application GetRunningApplication()
        {
            Guid classId;
            if (CLSIDFromProgID(ProgId, out classId) < 0)
            {
                return null;
            }

            object instance;
            if (GetActiveObject(ref classId, IntPtr.Zero, out instance) < 0)
            {
                return null;
            }

            return (Application)instance;
        }

        private static object FindPoint(PlanarSketch sketch, Point2d point)
        {
            foreach (SketchPoint sketchPoint in sketch.SketchPoints)
            {
                if (Math.Abs(sketchPoint.Geometry.X - point.X) < PointTolerance
                    && Math.Abs(sketchPoint.Geometry.Y - point.Y) < PointTolerance)
                {
                    return sketchPoint;
                }
            }

            return point;
        }

        private static Application StartApplication()
        {
            Type type = Type.GetTypeFromProgID(ProgId);
            if (type == null)
            {
                throw new InvalidOperationException(ConnectionErrorMessage);
            }

            return (Application)Activator.CreateInstance(type);
        }
    }
}
