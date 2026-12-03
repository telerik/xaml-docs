using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Input;
using Telerik.Windows.Controls.Map;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesVisualizationLayerHeaturesClustering : Window
    {
        public FeaturesVisualizationLayerHeaturesClustering()
        {
            this.InitializeComponent();
        }

        // >> radmap-features-visualization-layer-heatures-clustering-block_2-cs
        private void VisualizationLayer_ClustersInvalidated(object sender, System.EventArgs e)
        {
            // custom logic		
        }
        // << radmap-features-visualization-layer-heatures-clustering-block_2-cs

        // >> radmap-features-visualization-layer-heatures-clustering-block_7-cs
        private void ExpandClusterToPolygon(object sender, MouseButtonEventArgs e)
        {
            FrameworkElement element = sender as FrameworkElement;
            if (element != null)
            {
                ClusterData data = element.DataContext as ClusterData;
                if (data != null)
                {
                    if (data.ClusterState != ClusterState.ExpandedToPolygon)
                    {
                        data.HideExpanded = false;
                        data.ClusterState = ClusterState.ExpandedToPolygon;
                    }
                    else
                    {
                        data.ClusterState = ClusterState.Collapsed;
                    }
                }
            }

            e.Handled = true;
        }
        // << radmap-features-visualization-layer-heatures-clustering-block_7-cs

        // >> radmap-features-visualization-layer-heatures-clustering-block_8-cs
        private void ExpandCluster(object sender, MouseButtonEventArgs e)
        {
            FrameworkElement element = sender as FrameworkElement;
            if (element != null)
            {
                ClusterData data = element.DataContext as ClusterData;
                if (data != null)
                {
                    if (data.ClusterState != ClusterState.Expanded)
                    {
                        data.HideExpanded = false;
                        data.ClusterState = ClusterState.Expanded;
                    }
                    else
                    {
                        data.ClusterState = ClusterState.Collapsed;
                    }
                }
            }

            e.Handled = true;
        }
        // << radmap-features-visualization-layer-heatures-clustering-block_8-cs

    }
}