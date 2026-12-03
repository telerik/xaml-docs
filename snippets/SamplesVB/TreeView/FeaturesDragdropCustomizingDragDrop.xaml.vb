Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.DragDrop
Imports Telerik.Windows.Controls.TreeView

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class FeaturesDragdropCustomizingDragDrop
        Inherits Window
        Private xTreeView As RadTreeView

        Private Sub OnTreeViewDragOver(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
        End Sub

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-features-dragdrop-customizing-drag-drop-block_3-vb
        Private Sub DisableDropOnSpecificItem()
            Me.radTreeViewItem.IsDropAllowed = False
        End Sub
        ' << radtreeview-features-dragdrop-customizing-drag-drop-block_3-vb

        ' >> radtreeview-features-dragdrop-customizing-drag-drop-block_6-vb
        Private Sub DisableDragPreview()
            Me.radTreeView.IsDragPreviewEnabled = False
        End Sub
        ' << radtreeview-features-dragdrop-customizing-drag-drop-block_6-vb

        ' >> radtreeview-features-dragdrop-customizing-drag-drop-block_9-vb
        Private Sub DisableDragTooltip()
            Me.radTreeView.IsDragTooltipEnabled = False
        End Sub
        ' << radtreeview-features-dragdrop-customizing-drag-drop-block_9-vb

        ' >> radtreeview-features-dragdrop-customizing-drag-drop-block_12-vb
        Private Sub DisableDropPreviewLine()
            Me.radTreeView.IsDropPreviewLineEnabled = False
        End Sub
        ' << radtreeview-features-dragdrop-customizing-drag-drop-block_12-vb

        Private Sub WireUpDragOverHandler()
            ' >> radtreeview-features-dragdrop-customizing-drag-drop-block_14-vb
            Call DragDropManager.AddDragOverHandler(xTreeView, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnTreeViewDragOver), True)
            ' << radtreeview-features-dragdrop-customizing-drag-drop-block_14-vb
        End Sub

        ' >> radtreeview-features-dragdrop-customizing-drag-drop-block_16-vb
        Private Sub OnDragOver(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
            Dim options = TryCast(DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key), TreeViewDragDropOptions)
        End Sub
        ' << radtreeview-features-dragdrop-customizing-drag-drop-block_16-vb

        ' >> radtreeview-features-dragdrop-customizing-drag-drop-block_18-vb
        Private Sub OnDragOver2(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
            Dim options = TryCast(DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key), TreeViewDragDropOptions)
            If options IsNot Nothing AndAlso options.DropPosition <> DropPosition.Inside Then
                options.DropPosition = DropPosition.Inside
                options.UpdateDragVisual()
            End If
        End Sub
        ' << radtreeview-features-dragdrop-customizing-drag-drop-block_18-vb

    End Class
End Namespace
