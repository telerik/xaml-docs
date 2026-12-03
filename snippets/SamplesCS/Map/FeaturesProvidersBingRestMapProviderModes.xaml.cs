using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Map;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesProvidersBingRestMapProviderModes : Window
    {
        public FeaturesProvidersBingRestMapProviderModes()
        {
            this.InitializeComponent();
            // >> radmap-features-providers-bing-rest-map-provider-modes-block_3-cs
            this.bingRestMapProvider.Commands.RemoveAt(0);
            // << radmap-features-providers-bing-rest-map-provider-modes-block_3-cs
        }


        public void TestMainWindow()
        {
            // >> radmap-features-providers-bing-rest-map-provider-modes-block_2-cs
            this.bingRestMapProvider.RegisterSetSourceCommand(MapMode.CanvasGray, LocalizationManager.GetString("MapCanvasGrayCommand"));
            // << radmap-features-providers-bing-rest-map-provider-modes-block_2-cs
        }




    }
}