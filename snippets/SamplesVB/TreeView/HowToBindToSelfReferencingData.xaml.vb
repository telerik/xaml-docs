Imports System.Windows
Imports System.Globalization
Imports System
Imports System.Collections.ObjectModel
Imports System.Collections.Generic
Imports System.Collections.Specialized
Imports System.Windows.Data
Imports System.Linq

Namespace WpfApplication.SamplesCS.TreeView
    Friend Class HierarchyConverter
    End Class

    Public Partial Class HowToBindToSelfReferencingData
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-how-to-bind-to-self-referencing-data-block_2-vb
        Public Class DataItem

            Private _OwnerCollection As WpfApplication.SamplesCS.TreeView.HowToBindToSelfReferencingData.DataItemCollection
            Public Property Id As Integer
            Public Property ParentId As Integer
            Public Property Text As String

            Public Property OwnerCollection As DataItemCollection
                Get
                    Return _OwnerCollection
                End Get
                Protected Set(value As DataItemCollection)
                    _OwnerCollection = value
                End Set
            End Property

            Friend Sub SetOwnerCollection(collection As DataItemCollection)
                OwnerCollection = collection
            End Sub
        End Class
        ' << radtreeview-how-to-bind-to-self-referencing-data-block_2-vb

        ' >> radtreeview-how-to-bind-to-self-referencing-data-block_4-vb
        Public Class DataItemCollection
            Inherits ObservableCollection(Of DataItem)

            Private _AssociatedItem As WpfApplication.SamplesCS.TreeView.HowToBindToSelfReferencingData.DataItem
            Public Sub New()
                MyBase.New()
            End Sub

            Public Sub New(collection As IEnumerable(Of DataItem))
                MyBase.New(collection)
            End Sub

            Public Property AssociatedItem As DataItem
                Get
                    Return _AssociatedItem
                End Get
                Protected Set(value As DataItem)
                    _AssociatedItem = value
                End Set
            End Property

            Public Sub SetAssociatedItem(item As DataItem)
                AssociatedItem = item
            End Sub

            Protected Overrides Sub OnCollectionChanged(e As NotifyCollectionChangedEventArgs)
                MyBase.OnCollectionChanged(e)
                If e.Action = NotifyCollectionChangedAction.Add Then
                    For Each item As DataItem In e.NewItems
                        If AssociatedItem IsNot Nothing AndAlso item.ParentId <> AssociatedItem.Id Then
                            item.ParentId = AssociatedItem.Id
                        End If
                    Next
                End If
            End Sub
        End Class
        ' << radtreeview-how-to-bind-to-self-referencing-data-block_4-vb

        ' >> radtreeview-how-to-bind-to-self-referencing-data-block_9-vb
        Public Class HierarchyConverter
            Implements IValueConverter
            Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
                ' We are binding an item
                Dim item As DataItem = TryCast(value, DataItem)
                If item IsNot Nothing Then
                    Dim children = item.OwnerCollection.Where(Function(i) i.ParentId = item.Id)
                    Dim collection = New DataItemCollection(children)
                    collection.SetAssociatedItem(item)
                    Return collection
                End If

                ' We are binding the treeview
                Dim items As DataItemCollection = TryCast(value, DataItemCollection)
                If items IsNot Nothing Then
                    Dim children = items.Where(Function(i) i.ParentId = 0)
                    Return New DataItemCollection(children)
                End If
                Return Nothing
            End Function

            Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
                Throw New NotImplementedException()
            End Function
        End Class
        ' << radtreeview-how-to-bind-to-self-referencing-data-block_9-vb

        ' >> radtreeview-how-to-bind-to-self-referencing-data-block_11-vb
        Public Sub SetDataContext()
            Dim source = New DataItemCollection() From {
        New DataItem() With {
        .Text = "Item 1",
        .Id = 1,
        .ParentId = 0
    },
        New DataItem() With {
        .Text = "Item 2",
        .Id = 2,
        .ParentId = 0
    },
        New DataItem() With {
        .Text = "Item 3",
        .Id = 3,
        .ParentId = 0
    },
        New DataItem() With {
        .Text = "Item 1.1",
        .Id = 5,
        .ParentId = 1
    },
        New DataItem() With {
        .Text = "Item 1.2",
        .Id = 6,
        .ParentId = 1
    },
        New DataItem() With {
        .Text = "Item 1.3",
        .Id = 7,
        .ParentId = 1
    },
        New DataItem() With {
        .Text = "Item 2.1",
        .Id = 8,
        .ParentId = 2
    },
        New DataItem() With {
        .Text = "Item 2.2",
        .Id = 9,
        .ParentId = 2
    },
        New DataItem() With {
        .Text = "Item 2.3",
        .Id = 10,
        .ParentId = 2
    },
        New DataItem() With {
        .Text = "Item 3.1",
        .Id = 11,
        .ParentId = 3
    },
        New DataItem() With {
        .Text = "Item 3.2",
        .Id = 12,
        .ParentId = 3
    },
        New DataItem() With {
        .Text = "Item 3.3",
        .Id = 13,
        .ParentId = 3
    }
}

            For Each item In source
                item.SetOwnerCollection(source)
            Next

            DataContext = source
        End Sub
        ' << radtreeview-how-to-bind-to-self-referencing-data-block_11-vb

    End Class
End Namespace
