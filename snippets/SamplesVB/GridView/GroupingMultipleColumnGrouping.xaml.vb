Imports System.ComponentModel
Imports System.Windows
Imports Telerik.Windows.Data

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class GroupingMultipleColumnGrouping
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radgridview-grouping-multiple-column-grouping-block_2-vb
            Dim countryDescriptor As GroupDescriptor = New GroupDescriptor()
            countryDescriptor.Member = "Country"
            countryDescriptor.SortDirection = ListSortDirection.Ascending
            Me.radGridView.GroupDescriptors.Add(countryDescriptor)
            Dim titleDescriptor As GroupDescriptor = New GroupDescriptor()
            titleDescriptor.Member = "Title"
            titleDescriptor.SortDirection = ListSortDirection.Ascending
            Me.radGridView.GroupDescriptors.Add(titleDescriptor)
            ' << radgridview-grouping-multiple-column-grouping-block_2-vb
        End Sub
    End Class
End Namespace
