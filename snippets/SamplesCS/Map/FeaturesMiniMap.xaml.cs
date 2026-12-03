using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesMiniMap : Window
    {
        public FeaturesMiniMap()
        {
            this.InitializeComponent();
        }

        // >> radmap-features-mini-map-block_2-cs
        private const double MiniMapWidthScaleFactor = 0.15;
        private const double MiniMapHeightScaleFactor = 0.2;

        private void MapSizeChanged(object sender, SizeChangedEventArgs e)
        {
            this.MiniMap1.Width = e.NewSize.Width * MiniMapWidthScaleFactor;
            this.MiniMap1.Height = e.NewSize.Height * MiniMapHeightScaleFactor;
        }
        // << radmap-features-mini-map-block_2-cs

    }
}