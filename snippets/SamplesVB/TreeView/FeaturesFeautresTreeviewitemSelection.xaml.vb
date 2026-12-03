Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports Telerik.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class FeaturesFeautresTreeviewitemSelection
        Inherits Window
        Private myViewModel As MyViewModelType

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SelectItemMethod()
            ' >> radtreeview-features-feautres-treeviewitem-selection-block_3-vb
            Me.radTreeViewItem.IsSelected = True
            ' << radtreeview-features-feautres-treeviewitem-selection-block_3-vb
        End Sub

        Private Sub AddSelectedItemMethod()
            ' >> radtreeview-features-feautres-treeviewitem-selection-block_5-vb
            Me.radTreeView.SelectedItems.Add(Me.radTreeViewItem)
            ' << radtreeview-features-feautres-treeviewitem-selection-block_5-vb
        End Sub

        Private Sub AddSelectedViewModelMethod()
            ' >> radtreeview-features-feautres-treeviewitem-selection-block_7-vb
            Me.radTreeView.SelectedItems.Add(myViewModel)
            ' << radtreeview-features-feautres-treeviewitem-selection-block_7-vb
        End Sub

        ' >> radtreeview-features-feautres-treeviewitem-selection-block_10-vb
        Private Sub ChangeSelectionMode()
            Me.radTreeView.SelectionMode = SelectionMode.Multiple
        End Sub
        ' << radtreeview-features-feautres-treeviewitem-selection-block_10-vb

        ' >> radtreeview-features-feautres-treeviewitem-selection-block_13-vb
        Private Sub radTreeView_Selected(sender As Object, e As RadRoutedEventArgs)
            TryCast(e.Source, RadTreeViewItem).FontSize = 14
        End Sub
        ' << radtreeview-features-feautres-treeviewitem-selection-block_13-vb

        ' >> radtreeview-features-feautres-treeviewitem-selection-block_15-vb
        Private Sub radTreeView_SelectionChanged(sender As Object, e As SelectionChangedEventArgs)
            ' Get a reference to the treeview
            Dim treeView As RadTreeView = TryCast(sender, RadTreeView)

            ' Get the currently selected items
            Dim selectedItems = treeView.SelectedItems
            ' Get the newly added items to the collection
            Dim addedItems = e.AddedItems
            ' Get the removed items from the collection
            Dim removedItems = e.RemovedItems
        End Sub
        ' << radtreeview-features-feautres-treeviewitem-selection-block_15-vb

        ' >> radtreeview-features-feautres-treeviewitem-selection-block_17-vb
        Private Class MyViewModelType
            Public Property Title As String
            Public Property Price As String
            Public Property Children As IList(Of MyViewModelType)
        End Class
        ' << radtreeview-features-feautres-treeviewitem-selection-block_17-vb


        Private Sub radTreeView_PreviewSelected(sender As Object, e As RadRoutedEventArgs)

        End Sub

        Private Sub radTreeView_PreviewUnselected(sender As Object, e As RadRoutedEventArgs)

        End Sub

        Private Sub radTreeView_Unselected(sender As Object, e As RadRoutedEventArgs)

        End Sub

        Private Sub radTreeView_PreviewSelectionChanged(sender As Object, e As SelectionChangedEventArgs)

        End Sub
    End Class
End Namespace
