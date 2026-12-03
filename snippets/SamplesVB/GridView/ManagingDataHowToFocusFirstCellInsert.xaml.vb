Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ManagingDataHowToFocusFirstCellInsert
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-managing-data-how-to-focus-first-cell-insert-block_1-vb
        Private Sub clubsGrid_AddingNewDataItem(sender As Object, e As Telerik.Windows.Controls.GridView.GridViewAddingNewEventArgs)
            Dim grid = e.OwnerGridViewItemsControl
            grid.CurrentColumn = grid.Columns(0)
        End Sub
        ' << radgridview-managing-data-how-to-focus-first-cell-insert-block_1-vb
    End Class
End Namespace
