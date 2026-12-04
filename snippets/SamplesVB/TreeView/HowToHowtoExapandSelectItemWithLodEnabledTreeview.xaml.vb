Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports System.Linq
Imports System.ComponentModel
Imports System

Namespace WpfApplication.SamplesCS.TreeView
    Public Class ViewModelBase
        Implements INotifyPropertyChanged
        Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

        Protected Overridable Sub OnPropertyChanged(propertyName As String)
            RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
        End Sub
    End Class

    Public Partial Class HowToHowtoExapandSelectItemWithLodEnabledTreeview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-how-to-howto-exapand-select-item-with-lod-enabled-treeview-block_4-vb
        Public Class DataItem
            Inherits ViewModelBase
            Private titleField As String
            Private childrenField As List(Of DataItem)

            Public Property Title As String
                Get
                    Return titleField
                End Get
                Set(value As String)
                    If Not Equals(titleField, value) Then
                        titleField = value
                        OnPropertyChanged("Title")
                    End If
                End Set
            End Property

            Public ReadOnly Property Children As List(Of DataItem)
                Get
                    Return childrenField
                End Get
            End Property
        End Class
        ' << radtreeview-how-to-howto-exapand-select-item-with-lod-enabled-treeview-block_4-vb

        Public Class DataItem2
            Public Property Title As String
            Private children As List(Of DataItem)

            ' >> radtreeview-how-to-howto-exapand-select-item-with-lod-enabled-treeview-block_7-vb
            Public ReadOnly Property Children2 As List(Of DataItem)
                Get
                    If children Is Nothing Then
                        children = New List(Of DataItem)()
                        For i = 0 To 4
                            Dim item As DataItem = New DataItem() With {
                                .Title = String.Format("{0}.{1}", Title, i)
                            }
                            children.Add(item)
                        Next
                    End If
                    Return children
                End Get
            End Property
            ' << radtreeview-how-to-howto-exapand-select-item-with-lod-enabled-treeview-block_7-vb
        End Class

        Private Sub PopulateTreeView()
            ' >> radtreeview-how-to-howto-exapand-select-item-with-lod-enabled-treeview-block_5-vb
            Me.treeView.ItemsSource = Enumerable.Range(1, 10).[Select](Function(i) New DataItem() With {
    .Title = String.Format("Item {0}", i)
}).ToList()
            ' << radtreeview-how-to-howto-exapand-select-item-with-lod-enabled-treeview-block_5-vb
        End Sub

        ' >> radtreeview-how-to-howto-exapand-select-item-with-lod-enabled-treeview-block_9-vb
        Private Sub Button_Click_1(sender As Object, e As RoutedEventArgs)
            Dim headerAndIndexes As String() = Me.userInput.Text.Split(" "c)
            Dim indexes = Enumerable.LastOrDefault(headerAndIndexes).Split("."c)
            Dim areIndexesValid = False
            Dim i As Integer

            If headerAndIndexes IsNot Nothing AndAlso indexes IsNot Nothing Then
                For Each index In indexes
                    areIndexesValid = Integer.TryParse(index, i)
                Next

                If Enumerable.FirstOrDefault(headerAndIndexes).Contains("Item") AndAlso areIndexesValid Then
                    Dim item As RadTreeViewItem = Me.treeView.GetItemByPath(Me.GenetatePath(Me.userInput.Text))
                    If item IsNot Nothing Then
                        item.IsSelected = True
                        item.IsExpanded = True
                    End If
                End If
            End If
        End Sub

        Private Function GenetatePath(itemToExpand As String) As String
            Dim path = String.Empty
            Dim buffer As String
            Dim header = itemToExpand.Split(" "c)
            Dim indexes = Enumerable.LastOrDefault(header).Split("."c)

            header(0) = String.Format("{0} {1}", header(0), indexes(0))
            path = String.Format("{0}\", header(0))

            For i = 1 To indexes.Length - 1
                buffer = String.Format("{0}.{1}", header(0), indexes(i))
                header(0) = buffer
                path += String.Format("{0}\", buffer)
            Next
            Return path.TrimEnd("\"c)
        End Function
        ' << radtreeview-how-to-howto-exapand-select-item-with-lod-enabled-treeview-block_9-vb

    End Class
End Namespace
