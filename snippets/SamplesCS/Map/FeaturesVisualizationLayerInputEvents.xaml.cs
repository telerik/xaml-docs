using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Map;
using System.Windows.Input;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesVisualizationLayerInputEvents : Window
    {
        public FeaturesVisualizationLayerInputEvents()
        {
            this.InitializeComponent();
        }

        // >> radmap-features-visualization-layer-input-events-block_2-cs
        private void MapShapeVisualizationCreated(object sender, MapShapeOperationEventArgs e)
        {
            if (e.Visualization != null)
            {
                // Attach mouse events to the map shape visualization.
                e.Visualization.MouseEnter += this.Visualization_MouseEnter;
                e.Visualization.MouseLeave += this.Visualization_MouseLeave;
            }
        }

        private void MapShapeVisualizationRemoved(object sender, MapShapeOperationEventArgs e)
        {
            if (e.Visualization != null)
            {
                // Detach mouse events to the map shape visualization.
                e.Visualization.MouseEnter -= this.Visualization_MouseEnter;
                e.Visualization.MouseLeave -= this.Visualization_MouseLeave;
            }
        }

        private void Visualization_MouseEnter(object sender, MouseEventArgs e)
        {
            // Highlight shape when mouse enter.
            FrameworkElement elt = sender as FrameworkElement;
            if (elt != null)
            {
                MapShapeData data = elt.DataContext as MapShapeData;
                data.UseHighlightFill();
            }
        }

        private void Visualization_MouseLeave(object sender, MouseEventArgs e)
        {
            // Use regular fill when mouse leave the shape.
            FrameworkElement elt = sender as FrameworkElement;
            if (elt != null)
            {
                MapShapeData data = elt.DataContext as MapShapeData;
                data.UseRegularFill();
            }
        }
        // << radmap-features-visualization-layer-input-events-block_2-cs

    }
}