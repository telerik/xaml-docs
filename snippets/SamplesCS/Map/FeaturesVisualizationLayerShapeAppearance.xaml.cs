using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Map;
using System.Windows.Input;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesVisualizationLayerShapeAppearance : Window
    {
        public FeaturesVisualizationLayerShapeAppearance()
        {
            this.InitializeComponent();
        }

        // >> radmap-features-visualization-layer-shape-appearance-block_2-cs
        public partial class HighlightShapeOnMouseClick : UserControl
        {
            private void MapShapeVisualizationCreated(object sender, MapShapeOperationEventArgs e)
            {
                if (e.Visualization != null)
                {
                    // Attach mouse events to the map shape visualization.
                    e.Visualization.MouseLeftButtonDown += this.Visualization_MouseLeftButtonDown;
                }
            }

            private void MapShapeVisualizationRemoved(object sender, MapShapeOperationEventArgs e)
            {
                if (e.Visualization != null)
                {
                    // Detach mouse events to the map shape visualization.
                    e.Visualization.MouseLeftButtonDown -= this.Visualization_MouseLeftButtonDown;
                }
            }

            private void Visualization_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
            {
                FrameworkElement elt = sender as FrameworkElement;
                if (elt != null)
                {
                    MapShapeData data = elt.DataContext as MapShapeData;
                    if (data.IsHighlighted)
                    {
                        data.UseRegularFill();
                    }
                    else
                    {
                        data.UseHighlightFill();
                    }
                }

                e.Handled = true;
            }
        }

        // << radmap-features-visualization-layer-shape-appearance-block_2-cs
        private void MapShapeVisualizationCreated(object sender, MapShapeOperationEventArgs e)
        {

        }

        private void MapShapeVisualizationRemoved(object sender, MapShapeOperationEventArgs e)
        {

        }
    }
}