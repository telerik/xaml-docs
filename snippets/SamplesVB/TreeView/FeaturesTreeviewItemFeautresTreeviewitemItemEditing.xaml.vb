Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Windows
Imports System.Runtime.CompilerServices

Namespace WpfApplication.SamplesCS.TreeView
    Friend Module RadTreeViewItemExtensions
        <Extension()>
        Public Sub CommitEidt(item As RadTreeViewItem)
        End Sub
    End Module

    Public Partial Class FeaturesTreeviewItemFeautresTreeviewitemItemEditing
        Inherits Window
        Private radTreeViewItem As RadTreeViewItem

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SetEditableMethod()
            ' >> radtreeview-features-treeview-item-feautres-treeviewitem-item-editing-block_4-vb
            Me.radTreeView.IsEditable = True
            ' << radtreeview-features-treeview-item-feautres-treeviewitem-item-editing-block_4-vb
        End Sub

        Private Sub EnterEditModeMethod()
            ' >> radtreeview-features-treeview-item-feautres-treeviewitem-item-editing-block_6-vb
            radTreeViewItem.IsInEditMode = True
            ' << radtreeview-features-treeview-item-feautres-treeviewitem-item-editing-block_6-vb
        End Sub

        Private Sub ExitEditModeMethod()
            ' >> radtreeview-features-treeview-item-feautres-treeviewitem-item-editing-block_8-vb
            radTreeViewItem.IsInEditMode = False
            ' << radtreeview-features-treeview-item-feautres-treeviewitem-item-editing-block_8-vb
        End Sub

        Private Sub CommitEditMethod()
            ' >> radtreeview-features-treeview-item-feautres-treeviewitem-item-editing-block_10-vb
            radTreeViewItem.CommitEidt()
            ' << radtreeview-features-treeview-item-feautres-treeviewitem-item-editing-block_10-vb
        End Sub

        Private Sub CancelEditMethod()
            ' >> radtreeview-features-treeview-item-feautres-treeviewitem-item-editing-block_12-vb
            Me.radTreeViewItemFutsal.CancelEdit()
            ' << radtreeview-features-treeview-item-feautres-treeviewitem-item-editing-block_12-vb
        End Sub

        ' >> radtreeview-features-treeview-item-feautres-treeviewitem-item-editing-block_15-vb
        Private Sub radTreeView_PreviewEditStarted(sender As Object, e As RadRoutedEventArgs)
            Dim targetItem As RadTreeViewItem = TryCast(e.Source, RadTreeViewItem)
        End Sub
        ' << radtreeview-features-treeview-item-feautres-treeviewitem-item-editing-block_15-vb

        ' >> radtreeview-features-treeview-item-feautres-treeviewitem-item-editing-block_17-vb
        Private Sub radTreeView_Edited(sender As Object, e As RadTreeViewItemEditedEventArgs)
            TryCast(e.Source, RadTreeViewItem).Background = New SolidColorBrush(Colors.Red)
        End Sub
        ' << radtreeview-features-treeview-item-feautres-treeviewitem-item-editing-block_17-vb


        Private Sub radTreeView_EditStarted(sender As Object, e As RadTreeViewItemEditedEventArgs)

        End Sub

        Private Sub radTreeView_PreviewEditStarted(sender As Object, e As RadTreeViewItemEditedEventArgs)

        End Sub

        Private Sub radTreeView_PreviewEdited(sender As Object, e As RadTreeViewItemEditedEventArgs)

        End Sub

        Private Sub radTreeView_EditCanceled(sender As Object, e As RadTreeViewItemEditedEventArgs)

        End Sub
    End Class
End Namespace
