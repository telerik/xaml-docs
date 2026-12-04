Imports System.Collections.ObjectModel
Imports System.ComponentModel
Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Controls
Imports WpfApplication.SamplesCS.TreeView.HowToBringPathIntoView
Imports System.Runtime.CompilerServices

Namespace WpfApplication.SamplesCS.TreeView
    Public Module SampleViewModelExtensions
        <Extension()>
        Public Function GetItemByName(vm As SampleViewModel, name As String) As BusinessItem
            Return Nothing
        End Function
    End Module

    Public Partial Class Example
        Private myTreeView As RadTreeView
        Private textBox As TextBox
        Private Sub InitializeComponent()
        End Sub
    End Class

    Public Partial Class HowToBringPathIntoView
        Inherits Window


        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-how-to-bring-path-into-view-block_2-vb
        Public Class BusinessItem
            Private _Parent As WpfApplication.SamplesCS.TreeView.HowToBringPathIntoView.BusinessItem
            Public Sub New(parent As BusinessItem)
                Items = New ObservableCollection(Of BusinessItem)()
                Me.Parent = parent
            End Sub

            Public Property Items As ObservableCollection(Of BusinessItem)

            Public Property Parent As BusinessItem
                Get
                    Return _Parent
                End Get
                Private Set(value As BusinessItem)
                    _Parent = value
                End Set
            End Property
            Public Property Name As String
            Public Property IsSelected As Boolean

            Public Function GetPath() As String
                Dim path = Name
                Dim nextParent = Parent

                While nextParent IsNot Nothing
                    path = nextParent.Name & "\" & path
                    nextParent = nextParent.Parent
                End While

                Return path
            End Function
        End Class
        ' << radtreeview-how-to-bring-path-into-view-block_2-vb



        ' >> radtreeview-how-to-bring-path-into-view-block_6-vb
        Public Class SampleViewModel
            Inherits ObservableCollection(Of BusinessItem)
            Public Sub New()
                For i = 0 To 99
                    Dim bi1 As BusinessItem = New BusinessItem(Nothing) With {
    .Name = i.ToString(),
    .IsSelected = False
}

                    For j = 0 To 4
                        Dim bi2 As BusinessItem = New BusinessItem(bi1) With {
    .Name = bi1.Name & "." & j.ToString(),
    .IsSelected = False
}

                        For k = 0 To 4
                            Dim bi3 As BusinessItem = New BusinessItem(bi2) With {
    .Name = bi2.Name & "." & k.ToString(),
    .IsSelected = False
}
                            bi2.Items.Add(bi3)

                            For l = 0 To 4
                                Dim bi4 As BusinessItem = New BusinessItem(bi3) With {
    .Name = bi3.Name & "." & l.ToString(),
    .IsSelected = False
}
                                bi3.Items.Add(bi4)
                            Next
                        Next

                        bi1.Items.Add(bi2)
                    Next

                    Add(bi1)
                Next
            End Sub
        End Class
        ' << radtreeview-how-to-bring-path-into-view-block_6-vb

        Private Sub BringItem(sender As Object, e As RoutedEventArgs)

        End Sub

        Private Sub AddItem(sender As Object, e As RoutedEventArgs)

        End Sub
    End Class
    Friend Class WrapperClass2
        ' >> radtreeview-how-to-bring-path-into-view-block_8-vb
        Public Class SampleViewModel
            Inherits ObservableCollection(Of BusinessItem)
            Public Function GetItemByName(name As String) As BusinessItem
                Dim item As BusinessItem = Nothing
                Dim parts = If(Equals(name, Nothing), New String() {"0"}, name.Split("."c))
                For Each s In parts
                    Try
                        Dim index = Integer.Parse(s)

                        If item Is Nothing Then
                            item = If(index >= 0 AndAlso index < Items.Count, Me(index), Nothing)
                        Else
                            item = If(index >= 0 AndAlso index < item.Items.Count, item.Items(index), Nothing)
                        End If

                    Catch
                        item = Nothing
                        Exit For
                    End Try
                Next

                Return item
            End Function
        End Class

        ' << radtreeview-how-to-bring-path-into-view-block_8-vb
    End Class

    Friend Class WrapperClass


        Private myTreeView As RadTreeView
        Private parentBox As TextBox
        Private textBox As TextBox

        ' >> radtreeview-how-to-bring-path-into-view-block_13-vb
        Private sampleVM As SampleViewModel
        Public Sub SetDataSource()
            sampleVM = New SampleViewModel()
            myTreeView.ItemsSource = sampleVM

            textBox.Text = "90.3.3.3"

            Dim item = sampleVM.GetItemByName(textBox.Text)
            If item IsNot Nothing Then
                item.IsSelected = True
                Dim path As String = item.GetPath()
                myTreeView.BringPathIntoView(path)
            End If
        End Sub

        ' << radtreeview-how-to-bring-path-into-view-block_13-vb

        ' >> radtreeview-how-to-bring-path-into-view-block_15-vb
        Private Sub BringItem(sender As Object, e As RoutedEventArgs)
            Dim item = sampleVM.GetItemByName(textBox.Text)
            If item IsNot Nothing Then
                item.IsSelected = True
                Dim path As String = item.GetPath()
                myTreeView.BringPathIntoView(path)
            End If
        End Sub
        ' << radtreeview-how-to-bring-path-into-view-block_15-vb

        ' >> radtreeview-how-to-bring-path-into-view-block_17-vb
        Private Sub AddItem(sender As Object, e As RoutedEventArgs)
            Dim parent = sampleVM.GetItemByName(parentBox.Text)

            If parent IsNot Nothing Then
                Dim newItem As BusinessItem = New BusinessItem(parent) With {
    .Name = parent.Name & "." & parent.Items.Count.ToString(),
    .IsSelected = True
}

                parent.Items.Add(newItem)

                Dim path As String = newItem.GetPath()
                myTreeView.BringPathIntoView(path)
            End If
        End Sub
        ' << radtreeview-how-to-bring-path-into-view-block_17-vb

    End Class
    Friend Class WrapperClass3
        ' >> radtreeview-how-to-bring-path-into-view-block_4-vb
        Public Class BusinessItem
            Implements INotifyPropertyChanged
            Private selected As Boolean
            Public Property IsSelected As Boolean
                Get
                    Return selected
                End Get
                Set(value As Boolean)
                    If value <> selected Then
                        selected = value
                        OnPropertyChanged("IsSelected")
                    End If
                End Set
            End Property

            Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

            Protected Overridable Sub OnPropertyChanged(propertyName As String)
                RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
            End Sub
        End Class
        ' << radtreeview-how-to-bring-path-into-view-block_4-vb


    End Class
End Namespace
