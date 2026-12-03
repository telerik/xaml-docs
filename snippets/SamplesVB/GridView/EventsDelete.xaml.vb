Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports System

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class EventsDelete
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radgridview-events-delete-block_2-vb
            AddHandler Me.gridView.Deleting, AddressOf Me.gridView_Deleting
            ' << radgridview-events-delete-block_2-vb

            ' >> radgridview-events-delete-block_5-vb
            AddHandler Me.gridView.Deleted, AddressOf Me.gridView_Deleted
            ' << radgridview-events-delete-block_5-vb
        End Sub

        Private Sub gridView_Deleted(sender As Object, e As GridViewDeletedEventArgs)
            Throw New NotImplementedException()
        End Sub

        ' >> radgridview-events-delete-block_3-vb
        Protected itemsToBeDeleted As IEnumerable(Of Object)

        Private Sub gridView_Deleting(sender As Object, e As GridViewDeletingEventArgs)
            'store the items to be deleted
            itemsToBeDeleted = e.Items

            'cancel the event so the item is not deleted
            'and wait for the user confirmation
            e.Cancel = True
            'open the Confirm dialog
            Call RadWindow.Confirm("Are you sure?", New EventHandler(Of WindowClosedEventArgs)(AddressOf OnRadWindowClosed))
        End Sub

        Private Sub OnRadWindowClosed(sender As Object, e As WindowClosedEventArgs)
            'check whether the user confirmed
            Dim shouldDelete = If(e.DialogResult.HasValue, e.DialogResult.Value, False)
            If shouldDelete Then
                For Each club In itemsToBeDeleted
                    Me.gridView.Items.Remove(club)
                Next
            End If
        End Sub
        ' << radgridview-events-delete-block_3-vb


    End Class
End Namespace
