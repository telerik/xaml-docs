using System;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Map;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesVisualizationLayerReadingMapShapes : Window
    {
        public FeaturesVisualizationLayerReadingMapShapes()
        {
            this.InitializeComponent();
            // >> radmap-features-visualization-layer-reading-map-shapes-block_7-cs
            this.visualizationLayer.Reader.ToolTipFormat = "CNTRY_NAME";
            // << radmap-features-visualization-layer-reading-map-shapes-block_7-cs

            // >> radmap-features-visualization-layer-reading-map-shapes-block_9-cs
            this.visualizationLayer.Reader.ToolTipFormat = "{SQKM|F2}";
            // << radmap-features-visualization-layer-reading-map-shapes-block_9-cs

            // >> radmap-features-visualization-layer-reading-map-shapes-block_11-cs
            this.visualizationLayer.Reader.ToolTipFormat = "{CNTRY_NAME} - {SQKM|#,#.0} sq. km.";
            // << radmap-features-visualization-layer-reading-map-shapes-block_11-cs
        }




        // >> radmap-features-visualization-layer-reading-map-shapes-block_3-cs
        private void ExampleLoaded(object sender, RoutedEventArgs e)
        {
            this.busyIndicator.IsIndeterminate = false;
            this.busyIndicator.IsBusy = true;
            this.mapShapeDataReader.Source = new Uri("/TestMapFeatures;component/Resources/GeoData/zt06_d00.shp", UriKind.Relative);
        }

        private void OnProgressChanged(object sender, System.ComponentModel.ProgressChangedEventArgs e)
        {
            this.busyIndicator.ProgressValue = e.ProgressPercentage;
            if (e.ProgressPercentage >= 100)
            {
                this.busyIndicator.IsIndeterminate = true;
                this.busyIndicator.BusyContent = "Refresh layer";
            }
        }
        private void OnReadShapeDataCompleted(object sender, Telerik.Windows.Controls.Map.ReadShapeDataCompletedEventArgs e)
        {
            if (this.busyIndicator != null)
            {
                this.busyIndicator.IsBusy = false;
            }
        }
        // << radmap-features-visualization-layer-reading-map-shapes-block_3-cs

        AsyncShapeFileReader reader = new AsyncShapeFileReader();

        // >> radmap-features-visualization-layer-reading-map-shapes-block_5-cs
        private void AsyncShapeFileReader_PreviewReadShapeData(object sender, Telerik.Windows.Controls.Map.PreviewReadShapeDataCompletedEventArgs e)
        {
            if (e.Items.Count > 0)
            {
                var shape = e.Items[0];

                // if(....) your condition for cancelling here

                this.reader.CancelAsync();
            }
        }
        // << radmap-features-visualization-layer-reading-map-shapes-block_5-cs


        void Test12()
        {
            // >> radmap-features-visualization-layer-reading-map-shapes-block_15-cs
            this.mapShapeDataReader.SourceCollection.Add(
                new AsyncReaderSource()
                {
                    Source = new Uri("/TestMapFeatures;component/Resources/GeoData/Hotel/Hotel_base.shp", UriKind.RelativeOrAbsolute)
                });
            this.mapShapeDataReader.SourceCollection.Add(
                new AsyncReaderSource()
                {
                    Source = new Uri("/TestMapFeatures;component/Resources/GeoData/Hotel/Hotel_Corridors.shp", UriKind.RelativeOrAbsolute)
                });
            this.mapShapeDataReader.SourceCollection.Add(
                new AsyncReaderSource()
                {
                    Source = new Uri("/TestMapFeatures;component/Resources/GeoData/Hotel/Hotel_ServiceRooms.shp", UriKind.RelativeOrAbsolute)
                });
            this.mapShapeDataReader.SourceCollection.Add(
                new AsyncReaderSource()
                {
                    Source = new Uri("/TestMapFeatures;component/Resources/GeoData/Hotel/Hotel_LiftsAndLadders.shp", UriKind.RelativeOrAbsolute)
                });
            this.mapShapeDataReader.SourceCollection.Add(
                new AsyncReaderSource()
                {
                    Source = new Uri("/TestMapFeatures;component/Resources/GeoData/Hotel/Hotel_Rooms.shp", UriKind.RelativeOrAbsolute)
                });

            this.mapShapeDataReader.ReadAsync();
            // << radmap-features-visualization-layer-reading-map-shapes-block_15-cs
        }
    }
}