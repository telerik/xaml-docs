using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class FeaturesSelection : Window
    {
        public FeaturesSelection()
        {
            this.InitializeComponent();
            // >> radpivotgrid-features-selection-block_3-xaml
            var result = Clipboard.GetText(TextDataFormat.Text);
            // << radpivotgrid-features-selection-block_3-xaml
        }

    }
}