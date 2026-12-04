Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class PopulatingWithDataInCodeBehind
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-populating-with-data-in-code-behind-block_3-vb
        Private Sub AddTreeViewItems()
            Dim category As RadTreeViewItem = New RadTreeViewItem()
            category.Header = "Category1"
            category.Foreground = New SolidColorBrush(Colors.Green)
            Me.radTreeView.Items.Add(category)
            category = New RadTreeViewItem()
            category.Header = "Category2"
            category.Foreground = New SolidColorBrush(Colors.Purple)
            Me.radTreeView.Items.Add(category)
        End Sub
        ' << radtreeview-populating-with-data-in-code-behind-block_3-vb

        ' >> radtreeview-populating-with-data-in-code-behind-block_7-vb
        Private Sub RemoveTreeViewItem(itemToRemove As RadTreeViewItem)
            Me.radTreeView.Items.Remove(itemToRemove)
        End Sub
        ' << radtreeview-populating-with-data-in-code-behind-block_7-vb

    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TreeView.PopulatingWithDataInCodeBehindBlock4

    Public Class Block4Scaffold
        Private radTreeView As RadTreeView

        ' >> radtreeview-populating-with-data-in-code-behind-block_5-vb
        Private Sub AddTreeViewItems()
            Dim category As RadTreeViewItem = New RadTreeViewItem()
            category.Header = "Category1"
            category.Foreground = New SolidColorBrush(Colors.Green)
            radTreeView.Items.Add(category)

            ' Adding child items
            Dim product As RadTreeViewItem = New RadTreeViewItem()
            product.Header = "Product1.1"
            category.Items.Add(product)
            product = New RadTreeViewItem()
            product.Header = "Product1.1"
            category.Items.Add(product)

            category = New RadTreeViewItem()
            category.Header = "Category2"
            category.Foreground = New SolidColorBrush(Colors.Purple)
            radTreeView.Items.Add(category)

            ' Adding child items
            product = New RadTreeViewItem()
            product.Header = "Product2.1"
            category.Items.Add(product)
            product = New RadTreeViewItem()
            product.Header = "Product2.2"
            category.Items.Add(product)
        End Sub
        ' << radtreeview-populating-with-data-in-code-behind-block_5-vb
    End Class
End Namespace
