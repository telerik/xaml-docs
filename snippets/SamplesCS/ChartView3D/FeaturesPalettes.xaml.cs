using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;
using System.Windows;

namespace WpfApplication.SamplesCS.ChartView3D
{
    public partial class FeaturesPalettes : Window
    {
        RadCartesianChart3D chart;
        public FeaturesPalettes()
        {
            this.InitializeComponent();
            // >> radchartview3d-features-palettes-example_2_setting_a_palette_in_code-cs
            chart.Palette = Chart3DPalettes.Windows8;
            // << radchartview3d-features-palettes-example_2_setting_a_palette_in_code-cs
        }


    }
}