using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class FeaturesZooming : Window
    {
        public FeaturesZooming()
        {
            this.InitializeComponent();
            // >> radgridview-features-zooming-enabling_zooming_in_code_behind-cs
            this.radGridView.EnableMouseWheelScaling = true;
            // << radgridview-features-zooming-enabling_zooming_in_code_behind-cs

            // >> radgridview-features-zooming-setting_the_scalefactor_property_in_code_behind-cs
            this.radGridView.ScaleFactor = 2;
            // << radgridview-features-zooming-setting_the_scalefactor_property_in_code_behind-cs
        }


    }
}