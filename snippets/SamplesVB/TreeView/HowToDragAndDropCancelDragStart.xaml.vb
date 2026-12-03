Imports System.Windows
Imports Telerik.Windows.DragDrop
Imports Telerik.Windows.Controls.TreeView

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class HowToDragAndDropCancelDragStart
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub WireUpDragInitializeHandler1()
            ' >> radtreeview-how-to-drag-and-drop-cancel-drag-start-block_1-vb
            Call DragDropManager.AddDragInitializeHandler(Me.radTreeView, New DragInitializeEventHandler(AddressOf OnTreeViewDragInitialize), True)
            ' << radtreeview-how-to-drag-and-drop-cancel-drag-start-block_1-vb
        End Sub

        ' >> radtreeview-how-to-drag-and-drop-cancel-drag-start-block_2-vb
        Private Sub OnTreeViewDragInitialize(sender As Object, e As DragInitializeEventArgs)
            ' If the drag should be canceled set the data and the visual to null
            e.Data = Nothing
            e.DragVisual = Nothing
        End Sub
        ' << radtreeview-how-to-drag-and-drop-cancel-drag-start-block_2-vb

        Private Sub WireUpDragInitializeHandler2()
            ' >> radtreeview-how-to-drag-and-drop-cancel-drag-start-block_4-vb
            Call DragDropManager.AddDragInitializeHandler(Me.radTreeView, New DragInitializeEventHandler(AddressOf OnTreeViewDragInitialize2), True)
            ' << radtreeview-how-to-drag-and-drop-cancel-drag-start-block_4-vb
        End Sub

        ' >> radtreeview-how-to-drag-and-drop-cancel-drag-start-block_5-vb
        Private Sub OnTreeViewDragInitialize2(sender As Object, e As DragInitializeEventArgs)
            Dim options As TreeViewDragDropOptions = TryCast(DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key), TreeViewDragDropOptions)
            If options IsNot Nothing AndAlso options.DragSourceItem IsNot Nothing Then
                Dim draggedItem = options.DragSourceItem
                If draggedItem.Header.Equals("Sport Categories") Then
                    e.Data = Nothing
                    e.DragVisual = Nothing
                End If
            End If
        End Sub
        ' << radtreeview-how-to-drag-and-drop-cancel-drag-start-block_5-vb

    End Class
End Namespace
