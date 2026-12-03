Imports System.Windows
Imports System.Collections.ObjectModel
Imports System.Linq

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class MainWindow
        Inherits Window

        ' >> radtreeview-populating-with-data-hierarchical-data-templates-block_2-vb
        Public Class MyItem
            Public Property Title As String
            Public Sub New()
                SubItems = New ObservableCollection(Of MyItem)()
            End Sub
            Public Property SubItems As ObservableCollection(Of MyItem)
        End Class

        Public Class MyViewModel
            Inherits ViewModelBase
            Public Property Data As ObservableCollection(Of MyItem)
            Public Sub New()
                Data = New ObservableCollection(Of MyItem)()
                GetData()
            End Sub

            Private Sub GetData()
                For Each num In Enumerable.Range(1, 5)
                    Dim item = New MyItem()
                    item.Title = String.Format("{0} {1}", "Item", num)
                    For i = 0 To 4
                        Dim child = New MyItem()
                        child.Title = String.Format("{0} {1}'s {2}", "Item", num, i)
                        item.SubItems.Add(child)
                        For j = 0 To 2
                            Dim grandChild = New MyItem()
                            grandChild.Title = String.Format("{0} {1} : {2}'s {3}", "Item", num, i, j)
                            child.SubItems.Add(grandChild)
                        Next
                    Next
                    Data.Add(item)
                Next
            End Sub
        End Class
        ' << radtreeview-populating-with-data-hierarchical-data-templates-block_2-vb

        ' >> radtreeview-populating-with-data-hierarchical-data-templates-block_5-vb
        Public Sub New()
            Me.InitializeComponent()
            DataContext = New MyViewModel()
        End Sub
        ' << radtreeview-populating-with-data-hierarchical-data-templates-block_5-vb

    End Class
End Namespace
