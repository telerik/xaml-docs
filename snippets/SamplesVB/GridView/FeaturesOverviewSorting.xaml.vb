Imports System.ComponentModel
Imports System.Windows
Imports Telerik.Windows.Data

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FeaturesOverviewSorting
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radgridview-features-overview-sorting-block_2-vb
            Dim descriptor As SortDescriptor = New SortDescriptor()
            descriptor.Member = "EmployeeID"
            descriptor.SortDirection = ListSortDirection.Ascending
            Me.radGridView.SortDescriptors.Add(descriptor)
            ' << radgridview-features-overview-sorting-block_2-vb
        End Sub
    End Class
End Namespace
