using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Diagrams.Core;
using Telerik.Windows.Controls.Diagrams;
using System.Collections.Generic;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class FeaturesRouting : Window
    {
        public FeaturesRouting()
        {
            this.InitializeComponent();

            // >> raddiagram-features-routing-example_4_specifing_raddiagram_in_xaml-cs
            this.diagram.RoutingService.Router = new CustomRouter();
            // << raddiagram-features-routing-example_4_specifing_raddiagram_in_xaml-cs
        }

        // >> raddiagram-features-routing-example_3_setting_orgtreerouter-cs
        public void MainPage()
        {
            InitializeComponent();
            OrgTreeRouter router = new OrgTreeRouter()
            {
                TreeLayoutType = TreeLayoutType.TreeDown,
                ConnectionOuterSpacing = 20,
            };
            this.diagram.RoutingService.Router = router;
        }
        // << raddiagram-features-routing-example_3_setting_orgtreerouter-cs

        // >> raddiagram-features-routing-example_4_specifing_raddiagram_in_xaml-cs
        private void RadButton_Click(object sender, RoutedEventArgs e)
        {
            PrepareShapesForTipOverTreeRouting();
            TreeLayoutSettings settings = new TreeLayoutSettings()
            {
                TreeLayoutType = TreeLayoutType.TipOverTree,
                UnderneathVerticalSeparation = 50,
                VerticalDistance = 50,
                UnderneathHorizontalOffset = 50,
                UnderneathVerticalTopOffset = 50
            };
            settings.Roots.Add(this.diagram.Shapes[0]);
            OrgTreeRouter router = new OrgTreeRouter()
            {
                TreeLayoutType = TreeLayoutType.TipOverTree,
                ConnectionOuterSpacing = 10
            };
            this.diagram.RoutingService.Router = router;
            this.diagram.Layout(LayoutType.Tree, settings);
        }

        private void PrepareShapesForTipOverTreeRouting()
        {
            foreach (var item in this.diagram.Shapes)
            {
                var connector = new RadDiagramConnector() { Offset = new Point(0.2, 1) };
                connector.Name = CustomConnectorPosition.TreeLeftBottom;
                item.Connectors.Add(connector);
            }
        }
        // << raddiagram-features-routing-example_4_specifing_raddiagram_in_xaml-cs

        // >> raddiagram-features-routing-example_4_specifing_raddiagram_in_xaml-cs
        public class CustomRouter : IRouter
        {
            public System.Collections.Generic.IList<Point> GetRoutePoints(IConnection connection, bool showLastLine)
            {
                List<Point> pointList = new List<Point>();
                Point start = connection.StartPoint;
                Point end = connection.EndPoint;

                pointList.Add(new Point(start.X + (end.X - start.X) * 0.45, start.Y));
                pointList.Add(new Point((start.X + end.X) / 2, (start.Y + end.Y) / 2 - 50));
                pointList.Add(new Point((start.X + end.X) / 2, (start.Y + end.Y) / 2 + 50));
                pointList.Add(new Point(start.X + (end.X - start.X) * 0.55, end.Y));

                return pointList;
            }
        }
        // << raddiagram-features-routing-example_4_specifing_raddiagram_in_xaml-cs


    }
}