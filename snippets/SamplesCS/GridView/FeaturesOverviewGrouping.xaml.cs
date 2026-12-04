using System.ComponentModel;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Data;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class FeaturesOverviewGrouping : Window
    {
        public FeaturesOverviewGrouping()
        {
            this.InitializeComponent();

            // >> radgridview-features-overview-grouping-example_1_grouping_applied_programmatically-cs
            GroupDescriptor descriptor = new GroupDescriptor();
            descriptor.Member = "Country";
            descriptor.SortDirection = ListSortDirection.Ascending;
            descriptor.DisplayContent = "Country Group";
            this.radGridView.GroupDescriptors.Add(descriptor);
            //You can create and add more descriptors here
            // << radgridview-features-overview-grouping-example_1_grouping_applied_programmatically-cs
        }


    }
}