using System;
using System.Windows;
using System.Windows.Media;
using Telerik.Windows.Controls;
using Telerik.Windows.Diagrams.Core;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class DiagramItemsRaddiagramsFeaturesConnections : Window
    {
        public DiagramItemsRaddiagramsFeaturesConnections()
        {
            this.InitializeComponent();
            // >> raddiagram-diagram-items-raddiagrams-features-connections-example_3_add_connectionpoints-cs
            xConnection.ConnectionPoints.Add(new Point(300, 140));
            xConnection.ConnectionPoints.Add(new Point(420, 200));
            xConnection.ConnectionPoints.Add(new Point(440, 300));
            // << raddiagram-diagram-items-raddiagrams-features-connections-example_3_add_connectionpoints-cs

            // >> raddiagram-diagram-items-raddiagrams-features-connections-example_6_set_bezier_offset-cs
            DiagramConstants.BezierAutoOffset = 40;
            // << raddiagram-diagram-items-raddiagrams-features-connections-example_6_set_bezier_offset-cs

            // >> raddiagram-diagram-items-raddiagrams-features-connections-example_7_add_connectionpoints_to_bezier_connection_type-cs
            this.xDiagram.Connections[0].ConnectionPoints[0] = new Point(100, 100);
            this.xDiagram.Connections[0].ConnectionPoints[1] = new Point(220, 200);
            this.xDiagram.Connections[0].IsModified = true;
            // << raddiagram-diagram-items-raddiagrams-features-connections-example_7_add_connectionpoints_to_bezier_connection_type-cs

            // >> raddiagram-diagram-items-raddiagrams-features-connections-example_8_using_setbezierhandles_method-cs
            (this.xDiagram.Connections[0] as RadDiagramConnection).SetBezierHandles(new Point(100, 100), new Point(220, 200));
            // << raddiagram-diagram-items-raddiagrams-features-connections-example_8_using_setbezierhandles_method-cs

            // >> raddiagram-diagram-items-raddiagrams-features-connections-example_10_add_connectionpoints_to_spline_connection-cs
            this.xDiagram.Connections[0].ConnectionPoints.Add(new Point(140, 20));
            this.xDiagram.Connections[0].ConnectionPoints.Add(new Point(250, 150));
            this.xDiagram.Connections[0].ConnectionPoints.Add(new Point(350, 50));
            // << raddiagram-diagram-items-raddiagrams-features-connections-example_10_add_connectionpoints_to_spline_connection-cs
        }



        // >> raddiagram-diagram-items-raddiagrams-features-connections-example_25_create_business_object-cs
        public class DataItem : ViewModelBase
        {
            private string ipAddress;
            public string IpAddress
            {
                get { return ipAddress; }
                set
                {
                    ipAddress = value;
                    this.OnPropertyChanged("IpAddress");
                }
            }
        }
        public void SetDataContext()
        {
            this.DataContext = new DataItem() { IpAddress = "192.168.92.0" };
        }
        // << raddiagram-diagram-items-raddiagrams-features-connections-example_25_create_business_object-cs

        // >> raddiagram-diagram-items-raddiagrams-features-connections-example_28_create_custom_connection-cs
        public class CustomConnection : RadDiagramConnection
        {
            protected override System.Windows.Media.Geometry CreateGeometry(BridgeType bridgeType, bool roundedCorners)
            {
                var newGeometry = new GeometryGroup();

                var startX = this.StartPoint.X;
                var startY = this.StartPoint.Y;

                var boundsLeft = Math.Min(this.StartPoint.X, this.EndPoint.X);
                var boundsTop = Math.Min(this.StartPoint.Y, this.EndPoint.Y);

                var offsetX = Math.Abs(this.EndPoint.X - this.StartPoint.X);
                var offsetY = Math.Abs(this.EndPoint.Y - this.StartPoint.Y);
                var segmentsCount = (int)Math.Max(3, Math.Max(offsetX / Math.Pow(offsetX, 0.5) / 3, offsetY / Math.Pow(offsetY, 0.5) / 3));

                var xStep = (this.EndPoint.X - this.StartPoint.X) / Math.Pow(segmentsCount, 2) / 2;
                var yStep = (this.EndPoint.Y - this.StartPoint.Y) / Math.Pow(segmentsCount, 2) / 2;

                for (int i = 1; i <= segmentsCount; i++)
                {

                    var center = new Point(startX + xStep * (2 * i * i - i) - boundsLeft, startY + yStep * (2 * i * i - i) - boundsTop);
                    newGeometry.Children.Add(new EllipseGeometry(center, Math.Max(2, Math.Abs(xStep) * i), Math.Max(2, Math.Abs(yStep) * i)));
                }
                return newGeometry;
            }
        }
        // << raddiagram-diagram-items-raddiagrams-features-connections-example_28_create_custom_connection-cs
    }
}