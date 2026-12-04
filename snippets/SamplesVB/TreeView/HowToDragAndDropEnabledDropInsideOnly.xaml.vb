Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.DragDrop
Imports Telerik.Windows.Controls.TreeView

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class HowToDragAndDropEnabledDropInsideOnly
        Inherits Window
        Private xTreeView As RadTreeView

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub WireUpDragOverHandler()
            ' >> radtreeview-how-to-drag-and-drop-enabled-drop-inside-only-block_3-vb
            Call DragDropManager.AddDragOverHandler(xTreeView, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnDragOver), True)
            ' << radtreeview-how-to-drag-and-drop-enabled-drop-inside-only-block_3-vb
        End Sub

        ' >> radtreeview-how-to-drag-and-drop-enabled-drop-inside-only-block_5-vb
        Private Sub OnDragOver(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
            Dim options = TryCast(DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key), TreeViewDragDropOptions)
            If options IsNot Nothing AndAlso options.DropPosition <> DropPosition.Inside Then
                options.DropPosition = DropPosition.Inside
                options.UpdateDragVisual()
            End If
        End Sub
        ' << radtreeview-how-to-drag-and-drop-enabled-drop-inside-only-block_5-vb

    End Class
End Namespace
