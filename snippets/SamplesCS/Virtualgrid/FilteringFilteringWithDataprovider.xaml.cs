using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Virtualgrid
{
    public partial class FilteringFilteringWithDataprovider : Window
    {
        private RadVirtualGrid VirtualGrid = new RadVirtualGrid();

        public FilteringFilteringWithDataprovider()
        {
            this.InitializeComponent();
        }

        private void Block1()
        {
            // >> radvirtualgrid-filtering-filtering-with-dataprovider-block_1-cs
            var descriptor = this.VirtualGrid.GetFilterDescriptorForColumn(0);
            // << radvirtualgrid-filtering-filtering-with-dataprovider-block_1-cs
        }

        private void Block2()
        {
            // >> radvirtualgrid-filtering-filtering-with-dataprovider-block_2-cs
            var distinctFilter = this.VirtualGrid.GetFilterDescriptorForColumn(0).DistinctFilter;
            distinctFilter.AddDistinctValue("Liverpool");
            distinctFilter.AddDistinctValue("Chelsea");
            // << radvirtualgrid-filtering-filtering-with-dataprovider-block_2-cs
        }

    }
}