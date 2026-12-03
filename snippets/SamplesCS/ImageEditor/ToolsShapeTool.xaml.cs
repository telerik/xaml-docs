using System.Windows;
using System.Windows.Media;
using Telerik.Windows.Controls;
using Telerik.Windows.Media.Imaging.Shapes;
using Telerik.Windows.Media.Imaging.Tools;

namespace WpfApplication.SamplesCS.ImageEditor
{
    public partial class ToolsShapeTool : Window
    {
        public ToolsShapeTool()
        {
            this.InitializeComponent();
            // >> radimageeditor-tools-shape-tool-example_5_add_custom_shape_to_the_shape_tool-cs
            ShapeTool tool = new ShapeTool();
            tool.Shapes.Add(new RectangleShape());
            tool.Shapes.Add(new EllipseShape());
            tool.Shapes.Add(new LineShape());
            tool.Shapes.Add(new TelerikLogo());
            // << radimageeditor-tools-shape-tool-example_5_add_custom_shape_to_the_shape_tool-cs
        }
    }

    // >> radimageeditor-tools-shape-tool-example_3_inherit_the_ishape_interface-cs
    public class TelerikLogo : IShape
    // << radimageeditor-tools-shape-tool-example_3_inherit_the_ishape_interface-cs
    {
        public string DisplayName => throw new System.NotImplementedException();

        public Geometry GetShapeGeometry()
        {
            throw new System.NotImplementedException();
        }
    }

    public class TelerikLogoImpl
    {
        // >> radimageeditor-tools-shape-tool-example_4_implement_custom_shape-cs
        public string DisplayName
        {
            get
            {
                return "Telerik";
            }
        }

        public Geometry GetShapeGeometry()
        {
            PathFigure outer = new PathFigure();
            outer.IsClosed = true;
            outer.StartPoint = new Point(0, 2.5);
            outer.Segments.Add(new LineSegment() { Point = new Point(2.5, 0) });
            outer.Segments.Add(new LineSegment() { Point = new Point(5, 2.5) });
            outer.Segments.Add(new LineSegment() { Point = new Point(7.5, 0) });
            outer.Segments.Add(new LineSegment() { Point = new Point(10, 2.5) });
            outer.Segments.Add(new LineSegment() { Point = new Point(9, 3.5) });
            outer.Segments.Add(new LineSegment() { Point = new Point(7.5, 2) });
            outer.Segments.Add(new LineSegment() { Point = new Point(6, 3.5) });
            outer.Segments.Add(new LineSegment() { Point = new Point(8.5, 6) });
            outer.Segments.Add(new LineSegment() { Point = new Point(5, 9.5) });
            outer.Segments.Add(new LineSegment() { Point = new Point(1.5, 6) });
            outer.Segments.Add(new LineSegment() { Point = new Point(4, 3.5) });
            outer.Segments.Add(new LineSegment() { Point = new Point(2.5, 2) });
            outer.Segments.Add(new LineSegment() { Point = new Point(1, 3.5) });

            PathFigure inner = new PathFigure();
            inner.StartPoint = new Point(3.5, 6);
            inner.IsClosed = true;
            inner.Segments.Add(new LineSegment() { Point = new Point(5, 7.5) });
            inner.Segments.Add(new LineSegment() { Point = new Point(6.5, 6) });
            inner.Segments.Add(new LineSegment() { Point = new Point(5, 4.5) });

            PathGeometry logoGeometry = new PathGeometry();
            logoGeometry.Figures.Add(inner);
            logoGeometry.Figures.Add(outer);

            return logoGeometry;
        }
        // << radimageeditor-tools-shape-tool-example_4_implement_custom_shape-cs
    }
}