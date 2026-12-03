using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Map;
using System;
using System.Windows.Controls;
using MaskedInputSample;

namespace WpfApplication.SamplesCS.Map
{
    public partial class HowToHowtoCustomZoomLevels : Window
    {
        public HowToHowtoCustomZoomLevels()
        {
            this.InitializeComponent();
        }
        // >> radmap-how-to-howto-custom-zoom-levels-block_2-cs

        private const string ImagePathFormat = "/Map;component/Silverlight/CustomCommands/Images/{0}.png";
        private AzureMapProvider provider;

        public void SetMap()
        {
            this.provider = new AzureMapProvider() { SubscriptionKey = "Your Subscription Key" };
            this.RadMap1.Provider = provider;
            this.RadMap1.InitializeCompleted += new EventHandler(RadMap1_InitializeCompleted);
        }

        private void RadMap1_InitializeCompleted(object sender, EventArgs e)
        {
            // remove the default zoom levels
            RadMap1.MapZoomBar.Commands.Clear();
            this.AddCustomZoomAction(15, "Downtown");
            this.AddCustomZoomAction(18, "Neighborhood");
            this.AddCustomZoomAction(20, "Block");
        }
        private void AddCustomZoomAction(int zoomLevel, string label)
        {
            string imagePath = string.Format(ImagePathFormat, label);
            this.RadMap1.MapZoomBar.RegisterSetZoomLevelCommand(zoomLevel,
                label,
                this.LayoutRoot.Resources["CustomCommandDataTemplate"] as DataTemplate,
                new Uri(imagePath, UriKind.RelativeOrAbsolute));
        }
        // << radmap-how-to-howto-custom-zoom-levels-block_2-cs

    }
}