Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ManagingDataUpdatingEntry
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub BeginGridEdit()
            ' >> radgridview-managing-data-updating-entry-block_1-vb
            Me.radGridView.BeginEdit()
            ' << radgridview-managing-data-updating-entry-block_1-vb
        End Sub

        ' >> radgridview-managing-data-updating-entry-block_3-vb
        Private Sub Button_Click(sender As Object, e As RoutedEventArgs)
            Me.radGridView.BeginEdit()
        End Sub
        ' << radgridview-managing-data-updating-entry-block_3-vb

        ' >> radgridview-managing-data-updating-entry-block_5-vb
        Private Sub radGridView_BeginningEdit(sender As Object, e As GridViewBeginningEditRoutedEventArgs)
        End Sub
        ' << radgridview-managing-data-updating-entry-block_5-vb

        ' >> radgridview-managing-data-updating-entry-block_6-vb
        Private Sub radGridView_RowEditEnded(sender As Object, e As GridViewRowEditEndedEventArgs)
            If e.EditAction Is GridViewEditAction.Cancel Then
                Return
            End If
            If e.EditOperationType Is GridViewEditOperationType.Edit Then
                'Update the entry in the data base based on your logic.
            End If
        End Sub
        ' << radgridview-managing-data-updating-entry-block_6-vb
    End Class
End Namespace
