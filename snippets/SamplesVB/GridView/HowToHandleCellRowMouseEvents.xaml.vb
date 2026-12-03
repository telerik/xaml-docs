Imports System.Windows
Imports Telerik.Windows.Controls.GridView
Imports System.Windows.Input

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class HowToHandleCellRowMouseEvents
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-how-to-handle-cell-row-mouse-events-example_1_handling_cellloaded-vb
        Private Sub RadGridView_CellLoaded(sender As Object, e As CellEventArgs)
            If TypeOf e.Cell Is GridViewHeaderCell Then
                e.Cell.AddHandler(MouseLeftButtonDownEvent, New MouseButtonEventHandler(AddressOf OnHeaderCellMouseLeftButtonDown), True)
            ElseIf TypeOf e.Cell Is GridViewCell Then
                e.Cell.AddHandler(MouseLeftButtonDownEvent, New MouseButtonEventHandler(AddressOf OnCellMouseLeftButtonDown), True)
            End If
        End Sub

        Private Sub OnHeaderCellMouseLeftButtonDown(sender As Object, mouseButtonEventArgs As MouseButtonEventArgs)
            MessageBox.Show("Left-clicked header cell!")
        End Sub

        Private Sub OnCellMouseLeftButtonDown(sender As Object, e As MouseButtonEventArgs)
            MessageBox.Show("Left-clicked cell!")
        End Sub
        ' << radgridview-how-to-handle-cell-row-mouse-events-example_1_handling_cellloaded-vb

        ' >> radgridview-how-to-handle-cell-row-mouse-events-example_2_handling_cellunloaded-vb
        Private Sub RadGridView_CellUnloaded(sender As Object, e As CellEventArgs)
            e.Cell.RemoveHandler(MouseLeftButtonDownEvent, New MouseButtonEventHandler(AddressOf OnHeaderCellMouseLeftButtonDown))
            e.Cell.RemoveHandler(MouseLeftButtonDownEvent, New MouseButtonEventHandler(AddressOf OnCellMouseLeftButtonDown))
        End Sub
        ' << radgridview-how-to-handle-cell-row-mouse-events-example_2_handling_cellunloaded-vb

        ' >> radgridview-how-to-handle-cell-row-mouse-events-example_3_handling_rowloaded_rowunloaded-vb
        Private Sub RadGridView_RowLoaded(sender As Object, e As RowLoadedEventArgs)
            If TypeOf e.Row Is GridViewRow AndAlso Not (TypeOf e.Row Is GridViewNewRow) Then
                e.Row.AddHandler(MouseRightButtonDownEvent, New MouseButtonEventHandler(AddressOf OnMouseRightButtonDown), True)
            End If
        End Sub

        Private Sub OnMouseRightButtonDown(sender As Object, mouseButtonEventArgs As MouseButtonEventArgs)
            Dim row = TryCast(sender, GridViewRow)
            Dim club = TryCast(row.DataContext, Club)
            MessageBox.Show($"Right-clicked {club.Name}!")
        End Sub
        ' << radgridview-how-to-handle-cell-row-mouse-events-example_3_handling_rowloaded_rowunloaded-vb

        ' >> radgridview-how-to-handle-cell-row-mouse-events-example_4_handling_cellunloaded-vb
        Private Sub RadGridView_RowUnloaded(sender As Object, e As RowUnloadedEventArgs)
            e.Row.RemoveHandler(MouseRightButtonDownEvent, New MouseButtonEventHandler(AddressOf OnMouseRightButtonDown))
        End Sub
        ' << radgridview-how-to-handle-cell-row-mouse-events-example_4_handling_cellunloaded-vb
    End Class
End Namespace
