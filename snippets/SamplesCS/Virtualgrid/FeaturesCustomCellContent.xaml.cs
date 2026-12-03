using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Virtualgrid
{
    public partial class FeaturesCustomCellContent : Window
    {
        public FeaturesCustomCellContent()
        {
            this.InitializeComponent();
        }

        // >> radvirtualgrid-features-custom-cell-content-block_2-cs
        private void VirtualGrid_CellTemplateNeeded(object sender, Telerik.Windows.Controls.VirtualGrid.CellTemplateEventArgs e)
        {
            if (e.ColumnIndex == 3)
            {
                e.DataTemplate = this.Resources["ImageTemplate"] as DataTemplate;
            }
        }
        // << radvirtualgrid-features-custom-cell-content-block_2-cs

    }
}