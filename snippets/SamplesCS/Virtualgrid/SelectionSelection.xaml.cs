using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls.VirtualGrid;

namespace WpfApplication.SamplesCS.Virtualgrid
{
    public partial class SelectionSelection : Window
    {
        public SelectionSelection()
        {
            this.InitializeComponent();
        }

        // >> radvirtualgrid-selection-selection-block_1-cs
        private void VirtualGrid_SelectedCellsChanging(object sender, VirtualGridSelectedCellsChangingEventArgs e)
        {

        }
        // << radvirtualgrid-selection-selection-block_1-cs

        // >> radvirtualgrid-selection-selection-block_2-cs
        private void VirtualGrid_SelectedCellsChanged(object sender, VirtualGridSelectedCellsChangedEventArgs e)
        {

        }
        // << radvirtualgrid-selection-selection-block_2-cs

        // >> radvirtualgrid-selection-selection-block_3-cs
        private void VirtualGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
        // << radvirtualgrid-selection-selection-block_3-cs

    }
}