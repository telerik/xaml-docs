using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Map;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesProvidersBingRestMapProviderBingMapRest : Window
    {
        public FeaturesProvidersBingRestMapProviderBingMapRest()
        {
            this.InitializeComponent();
            // >> radmap-features-providers-bing-rest-map-provider-bing-map-rest-block_2-cs
            BingRestMapProvider bingMap = new BingRestMapProvider(MapMode.Aerial, true, "Bing_Map_Key");
            this.radMap.Provider = bingMap;
            // << radmap-features-providers-bing-rest-map-provider-bing-map-rest-block_2-cs
        }



    }
}