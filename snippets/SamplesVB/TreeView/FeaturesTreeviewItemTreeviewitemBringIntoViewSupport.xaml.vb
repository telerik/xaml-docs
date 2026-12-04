Imports Telerik.Windows.Controls
Imports System
Imports System.Windows
Imports System.Linq
Imports System.Collections.Generic
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class FeaturesTreeviewItemTreeviewitemBringIntoViewSupport
        Inherits Window
        Private dataSource As List(Of MyViewModel)

        Public Class MyViewModel
            Private _Id As Integer

            Public Property Id As Integer
                Get
                    Return _Id
                End Get
                Protected Set(value As Integer)
                    _Id = value
                End Set
            End Property
            Public Property Title As String
        End Class

        Public Sub New()
            Me.InitializeComponent()
        End Sub
        Friend Class Wrapper

            Private radTreeViewItem As RadTreeViewItem

            ' >> radtreeview-features-treeview-item-treeviewitem-bring-into-view-support-block_3-vb
            Public Class MyViewModel
                Private _Id As Integer
                Private Shared idCounter As Integer
                Private titleField As String
                Public Sub New()
                    Id = Math.Min(Threading.Interlocked.Increment(idCounter), idCounter - 1)
                End Sub

                Public Property Id As Integer
                    Get
                        Return _Id
                    End Get
                    Protected Set(value As Integer)
                        _Id = value
                    End Set
                End Property
                Public Property Title As String
                    Get
                        Return titleField
                    End Get
                    Set(value As String)
                        If Not Equals(titleField, value) Then
                            titleField = value
                        End If
                    End Set
                End Property
            End Class
            '.....
            Public Sub SetSource()
                radTreeViewItem.ItemsSource = Enumerable.Range(1, 40).[Select](Function(i) New MyViewModel() With {
    .Title = "Item " & i.ToString()
}).ToList()
            End Sub
            ' << radtreeview-features-treeview-item-treeviewitem-bring-into-view-support-block_3-vb
        End Class
        ' >> radtreeview-features-treeview-item-treeviewitem-bring-into-view-support-block_5-vb
        Private Sub BringItemIntoView()
            Me.RadTreeViewItem.BringIndexIntoView(20)
        End Sub
        ' << radtreeview-features-treeview-item-treeviewitem-bring-into-view-support-block_5-vb

        ' >> radtreeview-features-treeview-item-treeviewitem-bring-into-view-support-block_7-vb
        Private Sub BringItemIntoView2()
            Dim viewModel = dataSource.First(Function(v) Equals(v.Title, "Item 20"))
            Me.RadTreeViewItem.BringItemIntoView(viewModel)
        End Sub
        ' << radtreeview-features-treeview-item-treeviewitem-bring-into-view-support-block_7-vb

        ' >> radtreeview-features-treeview-item-treeviewitem-bring-into-view-support-block_10-vb
        Public Class MainViewModel
            Inherits ObservableCollection(Of DataItem)
            Public Sub New()
                For i = 0 To 24
                    Dim item As DataItem = New DataItem() With {
                        .Name = String.Format("Item {0}", i)
                    }
                    For j = 0 To 2
                        item.Children.Add(New DataItem With {
                            .Name = String.Format("Item {0}.{1}", i, j)
                        })
                    Next
                    Add(item)
                Next
            End Sub
        End Class

        Public Class DataItem
            Public Property Name As String
            Public Property Children As ObservableCollection(Of DataItem)

            Public Sub New()
                Children = New ObservableCollection(Of DataItem)()
            End Sub
        End Class
        ' << radtreeview-features-treeview-item-treeviewitem-bring-into-view-support-block_10-vb

        Private Sub BringPathIntoViewMethod()
            ' >> radtreeview-features-treeview-item-treeviewitem-bring-into-view-support-block_12-vb
            Dim path = "Item 10\Item 10.1"
            Me.myTreeView.BringPathIntoView(path)
            ' << radtreeview-features-treeview-item-treeviewitem-bring-into-view-support-block_12-vb
        End Sub

        Private Sub BringPathIntoViewWithOffsetMethod()
            ' >> radtreeview-features-treeview-item-treeviewitem-bring-into-view-support-block_14-vb
            Dim path = "Item 10\Item 10.1"
            Me.myTreeView.BringPathIntoView(path, New Point(0, 100))
            ' << radtreeview-features-treeview-item-treeviewitem-bring-into-view-support-block_14-vb
        End Sub

    End Class
End Namespace
