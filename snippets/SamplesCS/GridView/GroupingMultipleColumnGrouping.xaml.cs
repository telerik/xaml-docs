using System.ComponentModel;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Data;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class GroupingMultipleColumnGrouping : Window
    {
        public GroupingMultipleColumnGrouping()
        {
            this.InitializeComponent();
            // >> radgridview-grouping-multiple-column-grouping-block_2-cs
            GroupDescriptor countryDescriptor = new GroupDescriptor();
            countryDescriptor.Member = "Country";
            countryDescriptor.SortDirection = ListSortDirection.Ascending;
            this.radGridView.GroupDescriptors.Add(countryDescriptor);
            GroupDescriptor titleDescriptor = new GroupDescriptor();
            titleDescriptor.Member = "Title";
            titleDescriptor.SortDirection = ListSortDirection.Ascending;
            this.radGridView.GroupDescriptors.Add(titleDescriptor);
            // << radgridview-grouping-multiple-column-grouping-block_2-cs
        }
    }
}