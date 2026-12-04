Imports System.Windows
Imports Telerik.Windows.DragDrop
Imports Telerik.Windows.Controls.TreeView

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class HowToDragAndDropCancelDrop
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub WireUpDropHandler1()
            ' >> radtreeview-how-to-drag-and-drop-cancel-drop-block_1-vb
            Call DragDropManager.AddDropHandler(Me.radTreeView, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnDrop), True)
            ' << radtreeview-how-to-drag-and-drop-cancel-drop-block_1-vb
        End Sub

        ' >> radtreeview-how-to-drag-and-drop-cancel-drop-block_2-vb
        Private Sub OnDrop(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
            Dim options As TreeViewDragDropOptions = TryCast(DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key), TreeViewDragDropOptions)
            If options IsNot Nothing AndAlso options.DragSourceItem IsNot Nothing Then
                ' cancel the drop operation under a certain condition
                options.DropAction = DropAction.None
            End If
        End Sub
        ' << radtreeview-how-to-drag-and-drop-cancel-drop-block_2-vb

        Private Sub WireUpDropHandler2()
            ' >> radtreeview-how-to-drag-and-drop-cancel-drop-block_4-vb
            Call DragDropManager.AddDropHandler(Me.radTreeView, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnDrop2), True)
            ' << radtreeview-how-to-drag-and-drop-cancel-drop-block_4-vb
        End Sub

        ' >> radtreeview-how-to-drag-and-drop-cancel-drop-block_5-vb
        Private Sub OnDrop2(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
            Dim options As TreeViewDragDropOptions = TryCast(DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key), TreeViewDragDropOptions)
            If options IsNot Nothing AndAlso options.DragSourceItem IsNot Nothing Then
                Dim dropTargetItem = options.DropTargetItem
                If Equals(dropTargetItem.Header.ToString(), "Football") Then
                    options.DropAction = DropAction.None
                End If
            End If
        End Sub
        ' << radtreeview-how-to-drag-and-drop-cancel-drop-block_5-vb

    End Class
End Namespace
