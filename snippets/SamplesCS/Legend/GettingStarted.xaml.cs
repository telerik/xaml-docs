using System.Windows;
using System.Windows.Media;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Legend;

namespace WpfApplication.SamplesCS.Legend
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
        }

        // >> radlegend-getting-started-defining_radlegend_in_code-cs
        private void DefineLegendInCode()
        {
            RadLegend legend = new RadLegend();
            legend.Items = new LegendItemCollection()
            {
                new LegendItem() { Title = "Legend item 1", MarkerFill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF55AA33")) },
                new LegendItem() { Title = "Legend item 2", MarkerFill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFCC3399")) },
                new LegendItem() { Title = "Legend item 3", MarkerFill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF5511BB")) },
            };
        }
        // << radlegend-getting-started-defining_radlegend_in_code-cs
    }
}
