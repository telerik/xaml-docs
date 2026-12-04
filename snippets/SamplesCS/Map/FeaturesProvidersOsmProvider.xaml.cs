using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Map;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesProvidersOsmProvider : Window
    {

        public FeaturesProvidersOsmProvider()
        {
            this.InitializeComponent();
            // >> radmap-features-providers-osm-provider-block_2-cs
            OpenStreetMapProvider openStreetMap = new OpenStreetMapProvider("your-api-key");
            this.radMap.Provider = openStreetMap;
            // << radmap-features-providers-osm-provider-block_2-cs
        }



        // >> radmap-features-providers-osm-provider-block_5-cs
        OpenStreetMapProvider openStreeMapProvider = new OpenStreetMapProvider("your-api-key")
        {
            StandardModeUserAgent = "your custom user agent string"
        };
        // << radmap-features-providers-osm-provider-block_5-cs

    }
}