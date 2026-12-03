Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class HowToGetPreviousNextParentSiblingNode
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-how-to-get-previous-next-parent-sibling-node-block_4-vb
        Private Sub radTreeView_SelectionChanged(sender As Object, e As SelectionChangedEventArgs)
            ' Get a reference to the treeview
            Dim treeView As RadTreeView = TryCast(sender, RadTreeView)
            ' Get the currently selected items
            Dim selectedItems = treeView.SelectedItems
            Dim item As RadTreeViewItem = TryCast(selectedItems(0), RadTreeViewItem)
        End Sub
        ' << radtreeview-how-to-get-previous-next-parent-sibling-node-block_4-vb

        ' >> radtreeview-how-to-get-previous-next-parent-sibling-node-block_6-vb
        Private Sub radTreeView_SelectionChanged2(sender As Object, e As SelectionChangedEventArgs)
            ' Get a reference to the treeview
            Dim treeView As RadTreeView = TryCast(sender, RadTreeView)
            ' Get the currently selected items
            Dim selectedItems = treeView.SelectedItems
            Dim item As RadTreeViewItem = TryCast(selectedItems(0), RadTreeViewItem)

            ' Get the previous item and the previous sibling item
            Dim previousItem = item.PreviousItem
            Dim previousSiblingItem = item.PreviousSiblingItem
        End Sub
        ' << radtreeview-how-to-get-previous-next-parent-sibling-node-block_6-vb

        ' >> radtreeview-how-to-get-previous-next-parent-sibling-node-block_8-vb
        Private Sub radTreeView_SelectionChanged3(sender As Object, e As SelectionChangedEventArgs)
            ' Get a reference to the treeview
            Dim treeView As RadTreeView = TryCast(sender, RadTreeView)
            ' Get the currently selected items
            Dim selectedItems = treeView.SelectedItems
            Dim item As RadTreeViewItem = TryCast(selectedItems(0), RadTreeViewItem)
            ' Get the previous item and the previous sibling item
            Dim previousItem = item.PreviousItem
            Dim previousSiblingItem = item.PreviousSiblingItem

            ' Get the next item and the next sibling item
            Dim nextItem = item.NextItem
            Dim nextSiblingItem = item.NextSiblingItem
        End Sub
        ' << radtreeview-how-to-get-previous-next-parent-sibling-node-block_8-vb

        ' >> radtreeview-how-to-get-previous-next-parent-sibling-node-block_10-vb
        Private Sub radTreeView_SelectionChanged4(sender As Object, e As SelectionChangedEventArgs)
            ' Get a reference to the treeview
            Dim treeView As RadTreeView = TryCast(sender, RadTreeView)
            ' Get the currently selected items
            Dim selectedItems = treeView.SelectedItems
            Dim item As RadTreeViewItem = TryCast(selectedItems(0), RadTreeViewItem)
            ' Get the previous item and the previous sibling item
            Dim previousItem = item.PreviousItem
            Dim previousSiblingItem = item.PreviousSiblingItem

            ' Get the next item and the next sibling item
            Dim nextItem = item.NextItem
            Dim nextSiblingItem = item.NextSiblingItem

            ' Get the parent item and the root item
            Dim parentItem = item.ParentItem
            Dim rootItem = item.RootItem
        End Sub
        ' << radtreeview-how-to-get-previous-next-parent-sibling-node-block_10-vb

    End Class
End Namespace
