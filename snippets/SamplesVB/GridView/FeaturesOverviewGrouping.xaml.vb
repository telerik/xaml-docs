Imports System.ComponentModel
Imports System.Windows
Imports Telerik.Windows.Data

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FeaturesOverviewGrouping
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-features-overview-grouping-example_1_grouping_applied_programmatically-vb
            Dim descriptor As GroupDescriptor = New GroupDescriptor()
            descriptor.Member = "Country"
            descriptor.SortDirection = ListSortDirection.Ascending
            descriptor.DisplayContent = "Country Group"
            Me.radGridView.GroupDescriptors.Add(descriptor)
            'You can create and add more descriptors here
            ' << radgridview-features-overview-grouping-example_1_grouping_applied_programmatically-vb
        End Sub


    End Class
End Namespace
