using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class HowtoCreateCustomConnectioncap : Window
    {
        public HowtoCreateCustomConnectioncap()
        {
            this.InitializeComponent();
        }


    }
    // >> raddiagram-howto-create-custom-connectioncap-block_1-cs
    public class CustomConnection : RadDiagramConnection
    {
        protected override System.Windows.Media.PathFigure CreateSourceCapGeometry(System.Windows.Point startPoint, System.Windows.Point endPoint, ref System.Windows.Point baseLineStart)
        {
            baseLineStart = startPoint;
            var result = CreateMyCap(startPoint);

            return result;
        }

        protected override PathFigure CreateTargetCapGeometry(Point startPoint, Point endPoint, ref Point baseLineEnd)
        {
            baseLineEnd = startPoint;
            var result = this.CreateMyCap(startPoint);

            return result;
        }

        private PathFigure CreateMyCap(Point startPoint)
        {
            var result = new PathFigure();
            result.StartPoint = startPoint;

            result.Segments.Add(new LineSegment() { Point = new Point(startPoint.X, startPoint.Y - 2) });
            result.Segments.Add(new LineSegment() { Point = new Point(startPoint.X + 4, startPoint.Y - 5) });
            result.Segments.Add(new LineSegment() { Point = new Point(startPoint.X + 6, startPoint.Y - 3) });
            result.Segments.Add(new LineSegment() { Point = new Point(startPoint.X + 2, startPoint.Y) });

            result.Segments.Add(new LineSegment() { Point = new Point(startPoint.X + 6, startPoint.Y + 3) });
            result.Segments.Add(new LineSegment() { Point = new Point(startPoint.X + 4, startPoint.Y + 5) });
            result.Segments.Add(new LineSegment() { Point = new Point(startPoint.X, startPoint.Y + 2) });

            result.Segments.Add(new LineSegment() { Point = new Point(startPoint.X - 4, startPoint.Y + 5) });
            result.Segments.Add(new LineSegment() { Point = new Point(startPoint.X - 6, startPoint.Y + 3) });
            result.Segments.Add(new LineSegment() { Point = new Point(startPoint.X - 2, startPoint.Y) });

            result.Segments.Add(new LineSegment() { Point = new Point(startPoint.X - 6, startPoint.Y - 3) });
            result.Segments.Add(new LineSegment() { Point = new Point(startPoint.X - 4, startPoint.Y - 5) });
            result.Segments.Add(new LineSegment() { Point = new Point(startPoint.X, startPoint.Y - 2) });
            return result;
        }
    }
    // << raddiagram-howto-create-custom-connectioncap-block_1-cs
}