Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System
Imports System.Linq
Imports WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToWcfServiceModel
Imports TableItem = WpfApplication.SamplesCS.TreeView.HowToBindWcfServiceLoadOnDemand.TableItem

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class HowToBindWcfServiceLoadOnDemand
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-how-to-bind-wcf-service-load-on-demand-block_4-vb
        Public Class TableItem
            Public Sub New()
                Children = New List(Of TableItem)()
            End Sub
            Public Property Id As Integer
            Public Property ParentId As Integer
            Public Property Text As String
            Public Property Children As List(Of TableItem)
        End Class
        ' << radtreeview-how-to-bind-wcf-service-load-on-demand-block_4-vb

        ' >> radtreeview-how-to-bind-wcf-service-load-on-demand-block_8-vb
        Public Class HierarchicalDataSource
            Inherits ObservableCollection(Of TableItem)
            ' This list holds all the items that come from the web service result
            Private unsortedList As List(Of TableItem) = New List(Of TableItem)()
            Public Sub New()
                Dim serviceClient As SampleWcfServiceClient = New SampleWcfServiceClient()
                AddHandler serviceClient.LoadHierarchicalDataCompleted, New EventHandler(Of LoadHierarchicalDataCompletedEventArgs)(AddressOf serviceClient_LoadHierarchicalDataCompleted)
                serviceClient.LoadHierarchicalDataAsync()
            End Sub
            Private Sub serviceClient_LoadHierarchicalDataCompleted(sender As Object, e As LoadHierarchicalDataCompletedEventArgs)
                ' transfer all the items from the result to the unsorted list
                For Each resultItem In e.Result
                    Dim genericItem As TableItem = New TableItem() With {
    .Text = resultItem.Text,
    .Id = resultItem.Id,
    .ParentId = resultItem.ParentId
}
                    unsortedList.Add(genericItem)
                Next
                ' Get all the first level nodes.
                Dim rootNodes = unsortedList.Where(Function(x) x.ParentId = 0)
                ' Foreach root node, get all its children and add the node to the HierarchicalDataSource.
                ' see below how the FindChildren method works
                For Each node In rootNodes
                    FindChildren(node)
                    Add(node)
                Next
            End Sub

            ' >> radtreeview-how-to-bind-wcf-service-load-on-demand-block_10-vb
            Private Sub FindChildren(item As TableItem)
                ' find all the children of the item
                Dim children = unsortedList.Where(Function(x) x.ParentId = item.Id AndAlso x.Id <> item.Id)
                ' add the child to the item's children collection and call the FindChildren recursively, in case the child has children
                For Each child In children
                    ' By not calling iteratively FindChildren() here we prevent
                    ' the automatic loading of all items in the data
                    ' source and load only the next level in the hierarchy
                    item.Children.Add(child)
                Next
            End Sub
            ' << radtreeview-how-to-bind-wcf-service-load-on-demand-block_10-vb

            ' >> radtreeview-how-to-bind-wcf-service-load-on-demand-block_12-vb
            Public Sub LoadItemChildren(item As TableItem)
                For Each i In item.Children
                    FindChildren(i)
                Next
            End Sub
            ' << radtreeview-how-to-bind-wcf-service-load-on-demand-block_12-vb
        End Class
        ' << radtreeview-how-to-bind-wcf-service-load-on-demand-block_8-vb

        ' >> radtreeview-how-to-bind-wcf-service-load-on-demand-block_15-vb
        Private Sub radTreeView_Expanded(sender As Object, e As Telerik.Windows.RadRoutedEventArgs)
            Dim tree As RadTreeView = TryCast(sender, RadTreeView)
            Dim item As RadTreeViewItem = TryCast(e.OriginalSource, RadTreeViewItem)
            If tree IsNot Nothing AndAlso item IsNot Nothing Then
                ' Load the next level from the data hierarchy
                Dim source As HierarchicalDataSource = TryCast(Resources("Source"), HierarchicalDataSource)
                Dim ti As TableItem = TryCast(item.DataContext, TableItem)
                If ti IsNot Nothing AndAlso source IsNot Nothing Then
                    source.LoadItemChildren(ti)
                End If
            End If
        End Sub
        ' << radtreeview-how-to-bind-wcf-service-load-on-demand-block_15-vb

    End Class
    Friend Class HierarchicalDataSource
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TreeView.HowToBindWcfServiceLoadOnDemandStage1

    ' >> radtreeview-how-to-bind-wcf-service-load-on-demand-block_6-vb
    Public Class HierarchicalDataSource
        Inherits ObservableCollection(Of TableItem)
        Public Sub New()
        End Sub
    End Class
    ' << radtreeview-how-to-bind-wcf-service-load-on-demand-block_6-vb
End Namespace
