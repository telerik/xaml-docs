using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Virtualgrid
{
    public partial class FeaturesColumnAndRowResizing : Window
    {
        private RadVirtualGrid VirtualGrid = new RadVirtualGrid();

        public FeaturesColumnAndRowResizing()
        {
            this.InitializeComponent();
        }

        // >> radvirtualgrid-features-column-and-row-resizing-block_1-cs
        private void VirtualGrid_Loaded(object sender, RoutedEventArgs e)
        {
            this.VirtualGrid.FitColumnWidthToContent(1);
        }
        // << radvirtualgrid-features-column-and-row-resizing-block_1-cs

    }
}