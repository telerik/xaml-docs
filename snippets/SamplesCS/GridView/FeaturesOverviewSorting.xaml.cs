using System.ComponentModel;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Data;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class FeaturesOverviewSorting : Window
    {
        public FeaturesOverviewSorting()
        {
            this.InitializeComponent();
            // >> radgridview-features-overview-sorting-block_2-cs
            SortDescriptor descriptor = new SortDescriptor();
            descriptor.Member = "EmployeeID";
            descriptor.SortDirection = ListSortDirection.Ascending;
            this.radGridView.SortDescriptors.Add(descriptor);
            // << radgridview-features-overview-sorting-block_2-cs
        }
    }
}