Imports System.ComponentModel
Imports System.Windows
Imports Telerik.Windows.Controls.GridView
Imports Telerik.Windows.Data

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class SortingProgrammatic
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-sorting-programmatic-block_1-vb
            Dim csd As ColumnSortDescriptor = New ColumnSortDescriptor() With {
    .Column = Me.clubsGrid.Columns("Name"),
    .SortDirection = ListSortDirection.Descending
}
            Me.clubsGrid.SortDescriptors.Add(csd)
            ' << radgridview-sorting-programmatic-block_1-vb

            ' >> radgridview-sorting-programmatic-block_2-vb
            Dim descriptor As SortDescriptor = New SortDescriptor()
            descriptor.Member = "Title"
            descriptor.SortDirection = ListSortDirection.Ascending
            ' << radgridview-sorting-programmatic-block_2-vb
        End Sub

        Public Sub DummyMethod1()
            ' >> radgridview-sorting-programmatic-block_5-vb
            Dim csd As ColumnSortDescriptor = New ColumnSortDescriptor()
            Me.clubsGrid.SortDescriptors.Clear()
            csd.Column = Me.clubsGrid.Columns("Name")
            csd.SortDirection = ListSortDirection.Descending
            Me.clubsGrid.SortDescriptors.Add(csd)
            ' << radgridview-sorting-programmatic-block_5-vb
        End Sub

        Public Sub DummyMethod2()
            ' >> radgridview-sorting-programmatic-block_6-vb
            Dim csd As ColumnSortDescriptor = New ColumnSortDescriptor()
            Me.clubsGrid.SortDescriptors.Clear()
            csd.Column = Me.clubsGrid.Columns("Established")
            csd.SortDirection = ListSortDirection.Descending
            Me.clubsGrid.SortDescriptors.Add(csd)
            ' << radgridview-sorting-programmatic-block_6-vb
        End Sub
    End Class
End Namespace
