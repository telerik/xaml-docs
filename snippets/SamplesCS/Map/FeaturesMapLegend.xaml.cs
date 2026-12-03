using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Map;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesMapLegend : Window
    {
        public FeaturesMapLegend()
        {
            this.InitializeComponent();
            // >> radmap-features-map-legend-block_3-cs
            this.radMap.Provider = new EmptyProvider();
            // << radmap-features-map-legend-block_3-cs
        }



    }
}