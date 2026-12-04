Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class FeaturesDragdropDragDropLegacy
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-features-dragdrop-drag-drop-legacy-block_3-vb
        Private Sub radTreeView_PreviewDragEnded(sender As Object, e As RadTreeViewDragEndedEventArgs)
            e.Handled = True
        End Sub
        ' << radtreeview-features-dragdrop-drag-drop-legacy-block_3-vb

        ' >> radtreeview-features-dragdrop-drag-drop-legacy-block_5-vb
        Private Sub radTreeView_DragStarted(sender As Object, e As RadTreeViewDragEventArgs)
            Dim draggedItems = e.DraggedItems
        End Sub
        ' << radtreeview-features-dragdrop-drag-drop-legacy-block_5-vb

        ' >> radtreeview-features-dragdrop-drag-drop-legacy-block_7-vb
        Private Sub radTreeView_DragEnded(sender As Object, e As RadTreeViewDragEndedEventArgs)
            ' Get the dragged items.
            Dim draggedItems = e.DraggedItems
            ' Get the drop position.
            Dim dropPosition = e.DropPosition
            Select Case dropPosition
                Case DropPosition.After
                    MessageBox.Show("After")
                Case DropPosition.Before
                    MessageBox.Show("Before")
                Case DropPosition.Inside
                    MessageBox.Show("Inside")
            End Select
            ' Get is canceled
            Dim isCanceled = e.IsCanceled
            ' Target drop item
            Dim targetDropItem = e.TargetDropItem
            If Equals(targetDropItem.Header.ToString(), "Tennis") Then
                ' Do something
            End If
        End Sub
        ' << radtreeview-features-dragdrop-drag-drop-legacy-block_7-vb

    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TreeView.FeaturesDragdropDragDropLegacyBlock8

    Public Class DragEndedHandler2
        ' >> radtreeview-features-dragdrop-drag-drop-legacy-block_8-vb
        Private Sub radTreeView_DragEnded(sender As Object, e As RadTreeViewDragEndedEventArgs)
            ' Target drop item
            Dim targetDropItem = e.TargetDropItem
            If targetDropItem IsNot Nothing AndAlso Equals(targetDropItem.Header.ToString(), "Tennis") Then
                ' Do something
            End If
        End Sub
        ' << radtreeview-features-dragdrop-drag-drop-legacy-block_8-vb
    End Class
End Namespace
