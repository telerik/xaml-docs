using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Data;
using System.ComponentModel;

namespace WpfApplication.SamplesCS.DataServiceDataSource
{
    public partial class SortingProgrammaticSorting : Window
    {
        private RadDataServiceDataSource customersDataSource = new RadDataServiceDataSource();

        public SortingProgrammaticSorting()
        {
            this.InitializeComponent();
        }

        private void Block1()
        {
            // >> raddataservicedatasource-sorting-programmatic-sorting-block_1-cs

            SortDescriptor sd = new SortDescriptor();
            sd.Member = "ContactTitle";
            sd.SortDirection = ListSortDirection.Descending;
            this.customersDataSource.SortDescriptors.Add(sd);
            // << raddataservicedatasource-sorting-programmatic-sorting-block_1-cs
        }
    }
}