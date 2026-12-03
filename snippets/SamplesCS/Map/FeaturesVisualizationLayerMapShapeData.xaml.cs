using System.Windows;
using System.Windows.Media;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Map;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesVisualizationLayerMapShapeData : Window
    {
        public FeaturesVisualizationLayerMapShapeData()
        {
            this.InitializeComponent();
            // >> radmap-features-visualization-layer-map-shape-data-block_2-cs
            EllipseData ellipse = new EllipseData()
            {
                Location = new Location(43.4457539183824, 23.2927663758679),
                Height = 0.5,
                Width = 0.5,
                ShapeFill = new MapShapeFill()
                {
                    Fill = new SolidColorBrush(Color.FromArgb(127, 0, 240, 255)),
                    Stroke = new SolidColorBrush(Colors.Red),
                    StrokeThickness = 2
                }
            };

            this.visualizationLayer.Items.Add(ellipse);
            // << radmap-features-visualization-layer-map-shape-data-block_2-cs
        }


        void Test5()
        {
            // >> radmap-features-visualization-layer-map-shape-data-block_4-cs
            LineData line = new LineData()
            {
                Point1 = new Location(42.6957539183824, 23.3327663758679),
                Point2 = new Location(42.1429369264591, 24.7498095849434),
                ShapeFill = new MapShapeFill()
                {
                    Stroke = new SolidColorBrush(Colors.Red),
                    StrokeThickness = 2
                }
            };

            this.visualizationLayer.Items.Add(line);
            // << radmap-features-visualization-layer-map-shape-data-block_4-cs
        }
        void Test4()
        {

            // >> radmap-features-visualization-layer-map-shape-data-block_6-cs
            PathData path = new PathData()
            {
                ShapeFill = new MapShapeFill()
                {
                    Fill = new SolidColorBrush(Color.FromArgb(127, 0, 240, 255)),
                    Stroke = new SolidColorBrush(Colors.Red),
                    StrokeThickness = 2
                }
            };

            PathGeometryData geometry = new PathGeometryData();

            PathFigureData figure = new PathFigureData()
            {
                IsClosed = true,
                StartPoint = new Location(44.6957539183824, 23.3327663758679)
            };

            LineSegmentData segment = new LineSegmentData()
            {
                Point = new Location(44.1429369264591, 24.7498095849434)
            };
            figure.Segments.Add(segment);

            segment = new LineSegmentData()
            {
                Point = new Location(44.5131732087098, 27.4611884843576)

            };
            figure.Segments.Add(segment);

            segment = new LineSegmentData()
            {
                Point = new Location(45.2073941930888, 27.9275176988258)

            };
            figure.Segments.Add(segment);

            segment = new LineSegmentData()
            {
                Point = new Location(45.1957539183824, 23.5427663758679)

            };
            figure.Segments.Add(segment);

            geometry.Figures.Add(figure);
            path.Data = geometry;

            this.visualizationLayer.Items.Add(path);
            // << radmap-features-visualization-layer-map-shape-data-block_6-cs
        }
        void Test3()
        {
            // >> radmap-features-visualization-layer-map-shape-data-block_8-cs
            CombinedGeometryData combinedData = new CombinedGeometryData() { CombineMode = GeometryCombineMode.Xor };
            combinedData.Geometry1 = new EllipseGeometryData()
            {
                Center = new Location(43.1957539183824, 23.5427663758679),
                RadiusX = 0.4,
                RadiusY = 0.4,
            };

            combinedData.Geometry2 = new EllipseGeometryData()
            {
                Center = new Location(42.6957539183824, 23.3327663758679),
                RadiusX = 0.4,
                RadiusY = 0.4,
            };

            PathData path = new PathData();
            path.ShapeFill = new MapShapeFill()
            {
                Fill = new SolidColorBrush(Color.FromArgb(127, 0, 240, 255)),
                Stroke = new SolidColorBrush(Colors.Red),
                StrokeThickness = 1


            };
            path.Data = combinedData;

            this.visualizationLayer.Items.Add(path);
            // << radmap-features-visualization-layer-map-shape-data-block_8-cs
        }

        void Test2()
        {
            // >> radmap-features-visualization-layer-map-shape-data-block_10-cs
            PolygonData polygon = new PolygonData()
            {
                ShapeFill = new MapShapeFill()
                {
                    Fill = new SolidColorBrush(Color.FromArgb(127, 0, 240, 255)),
                    Stroke = new SolidColorBrush(Colors.Red),
                    StrokeThickness = 2
                }
            };

            LocationCollection points = new LocationCollection();
            points.Add(new Location(48, -104));
            points.Add(new Location(48, -108));
            points.Add(new Location(52, -108));
            points.Add(new Location(52, -104));

            polygon.Points = points;

            this.visualizationLayer.Items.Add(polygon);
            // << radmap-features-visualization-layer-map-shape-data-block_10-cs
        }

        void Test1()
        {
            // >> radmap-features-visualization-layer-map-shape-data-block_12-cs
            PolylineData polyline = new PolylineData()
            {
                ShapeFill = new MapShapeFill()
                {
                    Stroke = new SolidColorBrush(Colors.Red),
                    StrokeThickness = 2
                }
            };

            LocationCollection points = new LocationCollection();
            points.Add(new Location(44.6957539183824, 23.3327663758679));
            points.Add(new Location(44.1429369264591, 24.7498095849434));
            points.Add(new Location(44.5131732087098, 27.4611884843576));
            points.Add(new Location(45.2073941930888, 27.9275176988258));

            polyline.Points = points;

            this.visualizationLayer.Items.Add(polyline);
            // << radmap-features-visualization-layer-map-shape-data-block_12-cs
        }
        void Test6()
        {
            // >> radmap-features-visualization-layer-map-shape-data-block_14-cs
            RectangleData rect = new RectangleData()
            {
                Location = new Location(43.4457539183824, 23.2927663758679),
                Height = 0.5,
                Width = 0.5,
                RadiusX = 0.05,
                RadiusY = 0.05,
                ShapeFill = new MapShapeFill()
                {
                    Fill = new SolidColorBrush(Color.FromArgb(127, 0, 240, 255)),
                    Stroke = new SolidColorBrush(Colors.Red),
                    StrokeThickness = 2
                }
            };

            this.visualizationLayer.Items.Add(rect);
            // << radmap-features-visualization-layer-map-shape-data-block_14-cs
        }
    }
}