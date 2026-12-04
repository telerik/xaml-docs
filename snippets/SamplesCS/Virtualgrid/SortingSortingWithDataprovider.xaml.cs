using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Virtualgrid
{
    public partial class SortingSortingWithDataprovider : Window
    {
        private RadVirtualGrid VirtualGrid = new RadVirtualGrid();

        public SortingSortingWithDataprovider()
        {
            this.InitializeComponent();
        }

        private void Block1()
        {
            // >> radvirtualgrid-sorting-sorting-with-dataprovider-block_1-cs
            var sortDescriptor = this.VirtualGrid.GetSortDescriptorForColumn(0);
            // << radvirtualgrid-sorting-sorting-with-dataprovider-block_1-cs
        }

        private void Block2()
        {
            // >> radvirtualgrid-sorting-sorting-with-dataprovider-block_2-cs
            var sortDescriptor = this.VirtualGrid.GetSortDescriptorForColumn(0);
            sortDescriptor.SortDirection = System.ComponentModel.ListSortDirection.Ascending;
            // << radvirtualgrid-sorting-sorting-with-dataprovider-block_2-cs
        }

    }
}