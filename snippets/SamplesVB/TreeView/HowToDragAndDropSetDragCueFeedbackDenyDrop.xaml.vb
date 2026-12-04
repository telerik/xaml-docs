Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.DragDrop
Imports Telerik.Windows.Controls.TreeView

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class HowToDragAndDropSetDragCueFeedbackDenyDrop
        Inherits Window
        Friend Class Division
        End Class

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub OnDragOver(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
        End Sub

        Private Sub WireUpDragOverHandler()
            ' >> radtreeview-how-to-drag-and-drop-set-drag-cue-feedback-deny-drop-block_3-vb
            Call DragDropManager.AddDragOverHandler(Me.xTreeView, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnDragOver), True)
            ' << radtreeview-how-to-drag-and-drop-set-drag-cue-feedback-deny-drop-block_3-vb
        End Sub

        ' >> radtreeview-how-to-drag-and-drop-set-drag-cue-feedback-deny-drop-block_5-vb
        Private Sub OnDragOverTree(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
            Dim options = TryCast(DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key), TreeViewDragDropOptions)
            If options IsNot Nothing AndAlso options.DropPosition = DropPosition.Inside AndAlso options.DropTargetItem IsNot Nothing AndAlso TypeOf options.DropTargetItem.Item Is Division Then
                options.DropAction = DropAction.None
            End If
        End Sub
        ' << radtreeview-how-to-drag-and-drop-set-drag-cue-feedback-deny-drop-block_5-vb

    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TreeView.HowToDragAndDropSetDragCueFeedbackDenyDropStage2

    Public Class DragOverTreeHandler
        ' >> radtreeview-how-to-drag-and-drop-set-drag-cue-feedback-deny-drop-block_7-vb
        Private Sub OnDragOverTree(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
            Dim options = TryCast(DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key), TreeViewDragDropOptions)
            If options IsNot Nothing AndAlso options.DropPosition = DropPosition.Inside AndAlso options.DropTargetItem IsNot Nothing AndAlso TypeOf options.DropTargetItem.Item Is HowToDragAndDropSetDragCueFeedbackDenyDrop.Division Then
                options.DropAction = DropAction.None
                Dim dragVisual = TryCast(options.DragVisual, TreeViewDragVisual)
                If dragVisual IsNot Nothing Then
                    dragVisual.IsDropPossible = False
                    dragVisual.DropActionText = "Cannot drop into "
                End If

            End If
        End Sub
        ' << radtreeview-how-to-drag-and-drop-set-drag-cue-feedback-deny-drop-block_7-vb
    End Class
End Namespace
