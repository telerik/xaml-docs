Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class HowToIterateThroughTreeviewitems
        Inherits Window

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub WireUpLoaded()
            ' >> radtreeview-how-to-iterate-through-treeviewitems-block_2-vb
            AddHandler Loaded, New RoutedEventHandler(AddressOf IterateTreeViewItems_Loaded)
            ' << radtreeview-how-to-iterate-through-treeviewitems-block_2-vb
        End Sub

        ' >> radtreeview-how-to-iterate-through-treeviewitems-block_4-vb
        Private Sub IterateTreeViewItems_Loaded(sender As Object, e As RoutedEventArgs)
            GetContainers()
        End Sub

        Private Sub GetContainers()
            ' gets all nodes from the TreeView  
            Dim allTreeContainers = Me.GetAllItemContainers(Me.radTreeView)
            ' gets all nodes (recursively) for the first node  
            Dim firstNode As RadTreeViewItem = TryCast(Me.radTreeView.ItemContainerGenerator.ContainerFromIndex(0), RadTreeViewItem)
            If firstNode IsNot Nothing Then
                Dim firstNodeContainers = GetAllItemContainers(firstNode)
            End If
        End Sub

        Private Function GetAllItemContainers(itemsControl As ItemsControl) As Collection(Of RadTreeViewItem)
            Dim allItems As Collection(Of RadTreeViewItem) = New Collection(Of RadTreeViewItem)()
            For i = 0 To itemsControl.Items.Count - 1
                ' try to get the item Container  
                Dim childItemContainer As RadTreeViewItem = TryCast(itemsControl.ItemContainerGenerator.ContainerFromIndex(i), RadTreeViewItem)
                ' the item container maybe null if it is still not generated from the runtime  
                If childItemContainer IsNot Nothing Then
                    allItems.Add(childItemContainer)
                    Dim childItems = GetAllItemContainers(childItemContainer)
                    For Each childItem In childItems
                        allItems.Add(childItem)
                    Next
                End If
            Next
            Return allItems
        End Function
        ' << radtreeview-how-to-iterate-through-treeviewitems-block_4-vb

        ' >> radtreeview-how-to-iterate-through-treeviewitems-block_6-vb
        Private Sub IterateTreeViewItems_Loaded2(sender As Object, e As RoutedEventArgs)
            GetContainers2()
        End Sub

        Private Sub GetContainers2()
            ' gets all nodes from the TreeView  
            Dim allTreeContainers = Me.GetAllItemContainers2(Me.radTreeView)
            ' gets all nodes (recursively) for the first node  
            Dim firstNode As RadTreeViewItem = TryCast(Me.radTreeView.ItemContainerGenerator.ContainerFromIndex(0), RadTreeViewItem)
            If firstNode IsNot Nothing Then
                Dim firstNodeContainers = GetAllItemContainers2(firstNode)
            End If
        End Sub

        Private Function GetAllItemContainers2(itemsControl As ItemsControl) As Collection(Of RadTreeViewItem)
            Dim allItems As Collection(Of RadTreeViewItem) = New Collection(Of RadTreeViewItem)()
            For i = 0 To itemsControl.Items.Count - 1
                ' try to get the item Container  
                Dim childItemContainer As RadTreeViewItem = TryCast(itemsControl.ItemContainerGenerator.ContainerFromIndex(i), RadTreeViewItem)
                ' the item container maybe null if it is still not generated from the runtime  
                If childItemContainer IsNot Nothing Then
                    allItems.Add(childItemContainer)
                    Dim childItems = GetAllItemContainers2(childItemContainer)
                    For Each childItem In childItems
                        allItems.Add(childItem)
                    Next
                End If
            Next
            Return allItems
        End Function
        ' << radtreeview-how-to-iterate-through-treeviewitems-block_6-vb

    End Class
End Namespace
