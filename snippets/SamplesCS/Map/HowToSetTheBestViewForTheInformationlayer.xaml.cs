using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Map;
using System.Linq;

namespace WpfApplication.SamplesCS.Map
{
    public partial class HowToSetTheBestViewForTheInformationlayer : Window
    {
        public HowToSetTheBestViewForTheInformationlayer()
        {
            this.InitializeComponent();
        }
        RadMap radMap = new RadMap();
        InformationLayer informationLayer = new InformationLayer();
        // >> radmap-how-to-set-the-best-view-for-the-informationlayer-block_1-cs
        private void SetBestView()
        {
            LocationRect rect = this.informationLayer.GetBestView(this.informationLayer.Items.Cast<object>());
            rect.MapControl = this.radMap;
            this.radMap.Center = rect.Center;
            this.radMap.ZoomLevel = rect.ZoomLevel;
        }
        // << radmap-how-to-set-the-best-view-for-the-informationlayer-block_1-cs

    }
}