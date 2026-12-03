Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Windows.Controls
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.TreeListView
    Public Partial Class HowToScrollintoview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private listBringStart As Date
        Private list As ObservableCollection(Of DataItem)

        Public Partial Class Example
            Private treeList As RadTreeListView
            Private Sub InitializeComponent()
            End Sub
        End Class

        ' >> radtreelistview-how-to-scrollintoview-block_3-vb

        Public Class DataItem
            Inherits ViewModelBase
            Private nameField As String
            Public Property Name As String
                Get
                    Return nameField
                End Get
                Set(value As String)
                    If Not Equals(nameField, value) Then
                        nameField = value
                        OnPropertyChanged("Name")
                    End If
                End Set
            End Property

            Private childrenField As ObservableCollection(Of DataItem)
            Public ReadOnly Property Children As ObservableCollection(Of DataItem)
                Get
                    If childrenField Is Nothing Then
                        childrenField = New ObservableCollection(Of DataItem)()
                        For i = 0 To 99
                            Dim item As DataItem = New DataItem() With {
                                .Name = Name & "." & i.ToString()
                            }
                            childrenField.Add(item)
                        Next
                    End If
                    Return childrenField
                End Get
            End Property

            Public ReadOnly Property IsExpandable As Boolean
                Get
                    Return True
                End Get
            End Property
        End Class
        ' << radtreelistview-how-to-scrollintoview-block_3-vb

        ' >> radtreelistview-how-to-scrollintoview-block_5-vb

        Public Partial Class Example
            Inherits UserControl
            Private listBringStart As Date
            Private list As ObservableCollection(Of DataItem)

            Public Sub New()
                InitializeComponent()
                LoadData()
            End Sub

            Private Sub LoadData()
                list = New ObservableCollection(Of DataItem)()
                For i = 0 To 99
                    Dim root As DataItem = New DataItem() With {
                        .Name = "Item " & i.ToString()
                    }
                    list.Add(root)
                Next
                treeList.ItemsSource = list
            End Sub
        End Class
        ' << radtreelistview-how-to-scrollintoview-block_5-vb

        ' >> radtreelistview-how-to-scrollintoview-block_7-vb

        Private Sub RadButton_Click_1(sender As Object, e As RoutedEventArgs)
            listBringStart = Date.Now
            ScrollIntoViewRecursive(0, list(85))
        End Sub

        Private Sub ScrollIntoViewRecursive(level As Integer, item As DataItem)
            If level >= 20 Then
                Call MessageBox.Show(Date.Now.Subtract(listBringStart).TotalSeconds.ToString() & " sec.")
                Return
            End If
            Dim newItem = item.Children(85)
            Me.treeList.ScrollIntoViewAsync(item, Sub(f) ScrollIntoViewRecursive(Threading.Interlocked.Increment(level), newItem), True)
        End Sub
        ' << radtreelistview-how-to-scrollintoview-block_7-vb

        ' >> radtreelistview-how-to-scrollintoview-block_9-vb

        Private Sub RadButton_Click_2(sender As Object, e As RoutedEventArgs)
            Dim startTime = Date.Now

            Dim start = list(85)
            For i = 0 To 19
                Me.treeList.ExpandHierarchyItem(start)
                start = start.Children(85)
            Next
            Me.treeList.ScrollIntoView(start, False)
            Me.treeList.SelectedItems.Add(start)
            Dim [end] = Date.Now
            Call MessageBox.Show([end].Subtract(startTime).TotalSeconds.ToString() & " sec.")
        End Sub
        ' << radtreelistview-how-to-scrollintoview-block_9-vb

    End Class
End Namespace
