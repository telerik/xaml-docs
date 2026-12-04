Imports System.ComponentModel
Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.GridView
Imports Telerik.Windows.Data

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class GroupingProgrammaticGrouping
        Inherits Window
        Private clubsGrid As RadGridView

        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-grouping-programmatic-grouping-example_1_initiate_and_configure_group_descriptors-vb
            Dim descriptor As GroupDescriptor = New GroupDescriptor()
            descriptor.Member = "Country"
            descriptor.SortDirection = ListSortDirection.Ascending
            ' << radgridview-grouping-programmatic-grouping-example_1_initiate_and_configure_group_descriptors-vb

            ' >> radgridview-grouping-programmatic-grouping-example_3_add_descriptor_to_groupdescriptors_collection-vb
            Me.radGridView.GroupDescriptors.Add(descriptor)
            ' << radgridview-grouping-programmatic-grouping-example_3_add_descriptor_to_groupdescriptors_collection-vb

            ' >> radgridview-grouping-programmatic-grouping-example_4_set_the_displaycontent_property-vb
            Dim descriptor2 As GroupDescriptor = New GroupDescriptor()
            descriptor2.Member = "Country"
            descriptor2.SortDirection = ListSortDirection.Ascending
            descriptor2.DisplayContent = "Country Group"
            ' << radgridview-grouping-programmatic-grouping-example_4_set_the_displaycontent_property-vb

            ' >> radgridview-grouping-programmatic-grouping-example_5_add_columngroupdescriptor_to_radgridview-vb
            Me.radGridView.GroupDescriptors.Add(New ColumnGroupDescriptor() With {
    .Column = Me.radGridView.Columns("Name"),
    .SortDirection = ListSortDirection.Descending
})
            ' << radgridview-grouping-programmatic-grouping-example_5_add_columngroupdescriptor_to_radgridview-vb

            ' >> radgridview-grouping-programmatic-grouping-example_6_call_the_expandgroup_method_of_radgridview-vb
            Dim group = TryCast(clubsGrid.Items.Groups(1), IGroup)
            clubsGrid.ExpandGroup(group)
            ' << radgridview-grouping-programmatic-grouping-example_6_call_the_expandgroup_method_of_radgridview-vb

            ' >> radgridview-grouping-programmatic-grouping-example_7_call_the_isexpanded_method_of_radgridview-vb
            Dim isExpanded = clubsGrid.IsExpanded(clubsGrid.Items.Groups(1))
            ' << radgridview-grouping-programmatic-grouping-example_7_call_the_isexpanded_method_of_radgridview-vb
        End Sub
    End Class
End Namespace
