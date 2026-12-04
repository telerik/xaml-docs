Imports System
Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.TreeListView
    Public Partial Class HowToTreelistviewExpandAllHierarchy
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radtreelistview-how-to-treelistview-expand-all-hierarchy-block_2-vb
            AddHandler treeListView.DataLoaded, New EventHandler(Of EventArgs)(AddressOf treeListView_DataLoaded)
            ' << radtreelistview-how-to-treelistview-expand-all-hierarchy-block_2-vb
        End Sub

        Private treeListView As RadTreeListView



        ' >> radtreelistview-how-to-treelistview-expand-all-hierarchy-block_4-vb
        Private Sub treeListView_DataLoaded(sender As Object, e As EventArgs)
            RemoveHandler treeListView.DataLoaded, AddressOf treeListView_DataLoaded
            treeListView.ExpandAllHierarchyItems()
        End Sub
        ' << radtreelistview-how-to-treelistview-expand-all-hierarchy-block_4-vb

    End Class
End Namespace
