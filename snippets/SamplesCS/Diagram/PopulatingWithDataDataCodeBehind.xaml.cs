using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Diagrams;
using Telerik.Windows.Diagrams.Core;
using System.Windows.Controls;
using System.Windows.Media;
using WpfApplication.SamplesCS.DragDropManagerCode;
using System.Collections.Generic;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class PopulatingWithDataDataCodeBehind : Window
    {
        Grid LayoutRoot;
        public PopulatingWithDataDataCodeBehind()
        {
            this.InitializeComponent();
        }

        // >> raddiagram-populating-with-data-data-code-behind-block_1-cs
        private void GenerateRadDiagram()
        {
            RadDiagram diagram = new RadDiagram();

            RadDiagramShape shapeCloud = new RadDiagramShape()
            {
                Width = 180,
                Height = 100,
                Position = new Point() { X = 100, Y = 100 },
                Content = "Cloud"
            };
            shapeCloud.Geometry = ShapeFactory.GetShapeGeometry(CommonShapeType.CloudShape);

            RadDiagramShape dbShape = new RadDiagramShape()
            {
                Width = 80,
                Height = 100,
                Position = new Point() { X = 400, Y = 100 },
                Content = "DB"
            };
            dbShape.Geometry = ShapeFactory.GetShapeGeometry(FlowChartShapeType.Database2Shape);

            RadDiagramConnection connection = new RadDiagramConnection()
            {
                Source = shapeCloud,
                SourceConnectorPosition = ConnectorPosition.Right,
                Target = dbShape,
                TargetConnectorPosition = ConnectorPosition.Left,
                SourceCapType = CapType.Arrow4,
                TargetCapType = CapType.Arrow5Filled,
                Content = new TextBlock() { Text = " Connection ", Foreground = new SolidColorBrush() { Color = Colors.Blue } }
            };
            diagram.Items.Add(shapeCloud);
            diagram.Items.Add(dbShape);
            diagram.Items.Add(connection);
            diagram.SelectAll();

            this.LayoutRoot.Children.Add(diagram);
        }
        // << raddiagram-populating-with-data-data-code-behind-block_1-cs

        // >> raddiagram-populating-with-data-data-code-behind-block_2-cs
        public static RadDiagramShape CreateCircle(double radiusX, double radiusY, Point center)
        {
            return new RadDiagramShape();
        }
        public static RadDiagramShape CreateRectangle(Rect rect)
        {
            return new RadDiagramShape();
        }
        public static Geometry GetShapeGeometry(ArrowShapeType shapeType)
        {
            return ShapeFactory.GetShapeGeometry(shapeType);
        }
        public static Geometry GetShapeGeometry(CommonShapeType shapeType)
        {
            return ShapeFactory.GetShapeGeometry(shapeType);
        }
        public static Geometry GetShapeGeometry(FlowChartShapeType shapeType)
        {
            return ShapeFactory.GetShapeGeometry(shapeType);
        }
        // << raddiagram-populating-with-data-data-code-behind-block_2-cs
    }
}