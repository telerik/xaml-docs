using System.Net;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Map;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesProvidersArcgis : Window
    {
        public FeaturesProvidersArcgis()
        {
            this.InitializeComponent();
            // >> radmap-features-providers-arcgis-block_2-cs
            ArcGisMapProvider provider = new ArcGisMapProvider();
            provider.Mode = ArcGisMapMode.Physical;
            this.radMap.Provider = provider;
            // << radmap-features-providers-arcgis-block_2-cs
        }


        public void TestApp()
        {
            // >> radmap-features-providers-arcgis-block_3-cs
            // ArcGis rest services require TLS 1.2 protocol.
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            // << radmap-features-providers-arcgis-block_3-cs
        }

    }
}