using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Data;

namespace WpfApplication.SamplesCS.DataServiceDataSource
{
    public partial class FilteringProgrammaticFiltering : Window
    {
        private RadDataServiceDataSource radDataServiceDataSource = new RadDataServiceDataSource();

        public FilteringProgrammaticFiltering()
        {
            this.InitializeComponent();
        }

        private void Block1()
        {
            // >> raddataservicedatasource-filtering-programmatic-filtering-block_1-cs

            FilterDescriptor fd = new FilterDescriptor("PostalCode", FilterOperator.IsEqualTo, 1010);
            this.radDataServiceDataSource.FilterDescriptors.Add(fd);
            // << raddataservicedatasource-filtering-programmatic-filtering-block_1-cs
        }

        private void Block2()
        {
            // >> raddataservicedatasource-filtering-programmatic-filtering-block_2-cs

            CompositeFilterDescriptor cfd = new CompositeFilterDescriptor();
            cfd.LogicalOperator = FilterCompositionLogicalOperator.Or;
            FilterDescriptor f1 = new FilterDescriptor("City", FilterOperator.IsEqualTo, "Berlin");
            cfd.FilterDescriptors.Add(f1);
            FilterDescriptor f2 = new FilterDescriptor("City", FilterOperator.IsEqualTo, "Madrid");
            cfd.FilterDescriptors.Add(f2);
            this.radDataServiceDataSource.FilterDescriptors.Add(cfd);
            // << raddataservicedatasource-filtering-programmatic-filtering-block_2-cs
        }
    }
}