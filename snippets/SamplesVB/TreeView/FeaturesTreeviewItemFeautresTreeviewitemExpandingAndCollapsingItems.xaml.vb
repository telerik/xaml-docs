Imports System.Windows
Imports Telerik.Windows

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class FeaturesTreeviewItemFeautresTreeviewitemExpandingAndCollapsingItems
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-features-treeview-item-feautres-treeviewitem-expanding-and-collapsing-items-block_3-vb
        Private Sub ExpandTreeViewItem()
            Me.radTreeViewItem.IsExpanded = True
        End Sub
        Private Sub CollapseTreeViewItem()
            Me.radTreeViewItem.IsExpanded = False
        End Sub
        ' << radtreeview-features-treeview-item-feautres-treeviewitem-expanding-and-collapsing-items-block_3-vb

        ' >> radtreeview-features-treeview-item-feautres-treeviewitem-expanding-and-collapsing-items-block_5-vb
        Private Sub ExpandAllTreeViewItems()
            Me.radTreeView.ExpandAll()
        End Sub
        Private Sub CollapseAllTreeViewItems()
            Me.radTreeView.CollapseAll()
        End Sub
        ' << radtreeview-features-treeview-item-feautres-treeviewitem-expanding-and-collapsing-items-block_5-vb

        Private Sub SetSingleExpandPath()
            ' >> radtreeview-features-treeview-item-feautres-treeviewitem-expanding-and-collapsing-items-block_8-vb
            Me.radTreeView.IsSingleExpandPath = True
            ' << radtreeview-features-treeview-item-feautres-treeviewitem-expanding-and-collapsing-items-block_8-vb
        End Sub

        ' >> radtreeview-features-treeview-item-feautres-treeviewitem-expanding-and-collapsing-items-block_11-vb
        Private Sub ExpandItemByPath()
            Dim path = "Sport Categories|Cycling|Indoor Cycling"
            Me.radTreeView.ExpandItemByPath(path, "|")
        End Sub
        ' << radtreeview-features-treeview-item-feautres-treeviewitem-expanding-and-collapsing-items-block_11-vb

        ' >> radtreeview-features-treeview-item-feautres-treeviewitem-expanding-and-collapsing-items-block_13-vb
        Private Sub ExpandItemByPath2()
            Dim path = "Sport Categories|Cycling|Indoor Cycling"
            Me.radTreeView.PathSeparator = "|"
            Me.radTreeView.ExpandItemByPath(path)
        End Sub
        ' << radtreeview-features-treeview-item-feautres-treeviewitem-expanding-and-collapsing-items-block_13-vb

        ' >> radtreeview-features-treeview-item-feautres-treeviewitem-expanding-and-collapsing-items-block_19-vb
        Private Sub ExpandOnSingleClick()
            Me.radTreeView.IsExpandOnSingleClickEnabled = True
        End Sub
        Private Sub ExpandOnDoubleClick()
            Me.radTreeView.IsExpandOnDblClickEnabled = True
        End Sub
        ' << radtreeview-features-treeview-item-feautres-treeviewitem-expanding-and-collapsing-items-block_19-vb

        Private Sub radTreeView_PreviewExpanded(sender As Object, e As RadRoutedEventArgs)
        End Sub
        Private Sub radTreeView_Expanded(sender As Object, e As RadRoutedEventArgs)
        End Sub
        Private Sub radTreeView_PreviewCollapsed(sender As Object, e As RadRoutedEventArgs)
        End Sub
        Private Sub radTreeView_Collapsed(sender As Object, e As RadRoutedEventArgs)
        End Sub

    End Class
End Namespace
