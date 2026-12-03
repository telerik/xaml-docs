using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Map;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesProvidersBingRestMapProviderToplayer : Window
    {
        RadMap radMap;
        public FeaturesProvidersBingRestMapProviderToplayer()
        {
            this.InitializeComponent();
            // >> radmap-features-providers-bing-rest-map-provider-toplayer-block_1-cs
            BingRestMapProvider bingRestMapProvider = new BingRestMapProvider();
            bingRestMapProvider.ApplicationId = "Bing_Map_Key";
            bingRestMapProvider.Mode = MapMode.AerialOnDemand;
            bingRestMapProvider.TopLayer = BingTopLayer.TrafficFlow | BingTopLayer.Background;

            this.radMap.Provider = bingRestMapProvider;
            // << radmap-features-providers-bing-rest-map-provider-toplayer-block_1-cs
        }



    }
}