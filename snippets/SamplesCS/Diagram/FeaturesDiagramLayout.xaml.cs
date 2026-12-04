using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Diagrams.Core;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class FeaturesDiagramLayout : Window
    {
        public FeaturesDiagramLayout()
        {
            this.InitializeComponent();
        }

        // >> raddiagram-features-diagram-layout-block_2-cs
        private void Layout(object sender, RoutedEventArgs e)
        {
            diagram.Layout();
        }
        // << raddiagram-features-diagram-layout-block_2-cs

        // >> raddiagram-features-diagram-layout-block_4-cs
        private void RadButton_Click(object sender, RoutedEventArgs e)
        {
            SugiyamaSettings settings = new SugiyamaSettings()
            {
                HorizontalDistance = 50,
                VerticalDistance = 20,
                Orientation = Orientation.Horizontal,
                TotalMargin = new Size(20, 20),
                ShapeMargin = new Size(10, 10),
            };
            this.diagram.Layout(LayoutType.Sugiyama, settings);
        }
        // << raddiagram-features-diagram-layout-block_4-cs


    }
    class Wrapper23
    {
        RadDiagram diagram;
        // >> raddiagram-features-diagram-layout-block_5-cs
        private void RadButton_Click(object sender, RoutedEventArgs e)
        {
            TreeLayoutSettings settings = new TreeLayoutSettings()
            {
                TreeLayoutType = TreeLayoutType.TreeDown,
                VerticalDistance = 20,
            };
            settings.Roots.Add(this.diagram.Shapes[0]);
            this.diagram.Layout(LayoutType.Tree, settings);
        }
        // << raddiagram-features-diagram-layout-block_5-cs
    }

}