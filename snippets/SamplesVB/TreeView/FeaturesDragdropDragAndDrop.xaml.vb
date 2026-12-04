Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class FeaturesDragdropDragAndDrop
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-features-dragdrop-drag-and-drop-block_3-vb
        Private Sub EnableDragAndDrop()
            Me.radTreeView.IsDragDropEnabled = True
        End Sub
        ' << radtreeview-features-dragdrop-drag-and-drop-block_3-vb

        ' >> radtreeview-features-dragdrop-drag-and-drop-block_6-vb
        Private Sub EnableDragOfMultipleNodes()
            Me.radTreeView.SelectionMode = SelectionMode.Multiple
        End Sub
        ' << radtreeview-features-dragdrop-drag-and-drop-block_6-vb

    End Class
End Namespace
