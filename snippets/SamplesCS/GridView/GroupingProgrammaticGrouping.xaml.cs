using System.ComponentModel;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.GridView;
using Telerik.Windows.Data;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class GroupingProgrammaticGrouping : Window
    {
        private RadGridView clubsGrid;

        public GroupingProgrammaticGrouping()
        {
            this.InitializeComponent();

            // >> radgridview-grouping-programmatic-grouping-example_1_initiate_and_configure_group_descriptors-cs
            GroupDescriptor descriptor = new GroupDescriptor();
            descriptor.Member = "Country";
            descriptor.SortDirection = ListSortDirection.Ascending;
            // << radgridview-grouping-programmatic-grouping-example_1_initiate_and_configure_group_descriptors-cs

            // >> radgridview-grouping-programmatic-grouping-example_3_add_descriptor_to_groupdescriptors_collection-cs
            this.radGridView.GroupDescriptors.Add(descriptor);
            // << radgridview-grouping-programmatic-grouping-example_3_add_descriptor_to_groupdescriptors_collection-cs

            // >> radgridview-grouping-programmatic-grouping-example_4_set_the_displaycontent_property-cs
            GroupDescriptor descriptor2 = new GroupDescriptor();
            descriptor2.Member = "Country";
            descriptor2.SortDirection = ListSortDirection.Ascending;
            descriptor2.DisplayContent = "Country Group";
            // << radgridview-grouping-programmatic-grouping-example_4_set_the_displaycontent_property-cs

            // >> radgridview-grouping-programmatic-grouping-example_5_add_columngroupdescriptor_to_radgridview-cs
            this.radGridView.GroupDescriptors.Add(new ColumnGroupDescriptor()
            {
                Column = this.radGridView.Columns["Name"],
                SortDirection = ListSortDirection.Descending
            });
            // << radgridview-grouping-programmatic-grouping-example_5_add_columngroupdescriptor_to_radgridview-cs

            // >> radgridview-grouping-programmatic-grouping-example_6_call_the_expandgroup_method_of_radgridview-cs
            var group = this.clubsGrid.Items.Groups[1] as IGroup;
            this.clubsGrid.ExpandGroup(group);
            // << radgridview-grouping-programmatic-grouping-example_6_call_the_expandgroup_method_of_radgridview-cs

            // >> radgridview-grouping-programmatic-grouping-example_7_call_the_isexpanded_method_of_radgridview-cs
            bool isExpanded = this.clubsGrid.IsExpanded(this.clubsGrid.Items.Groups[1]);
            // << radgridview-grouping-programmatic-grouping-example_7_call_the_isexpanded_method_of_radgridview-cs
        }
    }
}