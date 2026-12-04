using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Map;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesInformationLayerShapeReder : Window
    {
        public FeaturesInformationLayerShapeReder()
        {
            this.InitializeComponent();
            // >> radmap-features-information-layer-shape-reder-block_2-cs
            this.informationLayer.Reader = new MapShapeReader();
            // << radmap-features-information-layer-shape-reder-block_2-cs

            // >> radmap-features-information-layer-shape-reder-block_4-cs
            this.informationLayer.Reader.ToolTipFormat = "CNTRY_NAME";
            // << radmap-features-information-layer-shape-reder-block_4-cs

            // >> radmap-features-information-layer-shape-reder-block_6-cs
            this.informationLayer.Reader.ToolTipFormat = "{SQKM|F2} sq.km.";
            // << radmap-features-information-layer-shape-reder-block_6-cs

            // >> radmap-features-information-layer-shape-reder-block_8-cs
            this.informationLayer.Reader.ToolTipFormat = "{CNTRY_NAME} - {SQKM|F2} sq.km.";
            // << radmap-features-information-layer-shape-reder-block_8-cs
        }



    }
}