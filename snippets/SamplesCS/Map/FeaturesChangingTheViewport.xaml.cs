using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Map;
using System.Linq;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesChangingTheViewport : Window
    {
        RadMap RadMap;
        public FeaturesChangingTheViewport()
        {
            this.InitializeComponent();
            // >> radmap-features-changing-the-viewport-block_1-cs
            this.RadMap.Zoom = 4.5;
            this.RadMap.Center = new Location(30, 65);
            // << radmap-features-changing-the-viewport-block_1-cs
        }



        // >> radmap-features-changing-the-viewport-block_2-cs
        private void RadButton_Click(object sender, RoutedEventArgs e)
        {
            LocationRect usaCoordinates = new LocationRect(
                new Location(50, -120),
                new Location(30, -70));

            this.RadMap.SetView(usaCoordinates, true);
        }
        // << radmap-features-changing-the-viewport-block_2-cs
        class WrapClass
        {
            RadMap RadMap;

            // >> radmap-features-changing-the-viewport-block_3-cs
            private void RadButton_Click(object sender, RoutedEventArgs e)
            {
                LocationRect usaCoordinates = new LocationRect(
                    new Location(50, -120),
                    new Location(30, -70));

                this.RadMap.SetView(usaCoordinates, 300);
            }
            // << radmap-features-changing-the-viewport-block_3-cs
        }
        VisualizationLayer visualizationLayer;
        // >> radmap-features-changing-the-viewport-block_4-cs
        private void SetBestView()
        {
            LocationRect rect = this.visualizationLayer.GetBestView(this.visualizationLayer.Items.Cast<object>());

            this.RadMap.SetView(rect, 300);
        }
        // << radmap-features-changing-the-viewport-block_4-cs

    }
}