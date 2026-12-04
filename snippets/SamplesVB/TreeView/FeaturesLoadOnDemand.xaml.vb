Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class FeaturesLoadOnDemand
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-features-load-on-demand-block_4-vb
        Private Sub EnableLoadOnDemand(radTreeViewItem As RadTreeViewItem)
            radTreeViewItem.IsLoadOnDemandEnabled = True
        End Sub
        ' << radtreeview-features-load-on-demand-block_4-vb

        ' >> radtreeview-features-load-on-demand-block_7-vb
        Private Sub RadTreeViewItem_LoadOnDemand(sender As Object, e As RadRoutedEventArgs)
            ' get the clicked Item
            Dim clickedItem As RadTreeViewItem = TryCast(sender, RadTreeViewItem)
            ' add the new items
            Dim newItem As RadTreeViewItem = New RadTreeViewItem() With {
    .Header = "Soccer"
}
            clickedItem.Items.Add(newItem)
        End Sub
        ' << radtreeview-features-load-on-demand-block_7-vb

        ' >> radtreeview-features-load-on-demand-block_10-vb
        Private Sub radTreeView_LoadOnDemand(sender As Object, e As RadRoutedEventArgs)
            ' get the treeview
            Dim tree As RadTreeView = TryCast(sender, RadTreeView)
            ' get the clicked Item
            Dim clickedItem As RadTreeViewItem = TryCast(e.OriginalSource, RadTreeViewItem)
            ' add the new items
            Dim newItem As RadTreeViewItem = New RadTreeViewItem() With {
    .Header = "New Item"
}
            clickedItem.Items.Add(newItem)
            clickedItem.IsLoadOnDemandEnabled = False
        End Sub
        ' << radtreeview-features-load-on-demand-block_10-vb

    End Class
End Namespace
