Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.ListBox
    Public Partial Class FeaturesSelecteditemssource
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> radlistbox-features-selecteditemssource-block_2-vb
    Public Class Item
        Public Sub New(name As String)
            Me.Name = name
        End Sub
        Public Property Name As String
    End Class
    ' << radlistbox-features-selecteditemssource-block_2-vb

    Public Class ViewModel
        Inherits ViewModelBase
        ' >> radlistbox-features-selecteditemssource-block_4-vb
        Private itemsField As ObservableCollection(Of Item)
        Private selectedItemsSourceField As ObservableCollection(Of Item)
        Public Sub New()
            Items = GetItems(100)
            SelectedItemsSource = New ObservableCollection(Of Item)() From {
                Items(0),
                Items(2),
                Items(4),
                Items(6),
                Items(7)
            }
        End Sub
        Public Property SelectedItemsSource As ObservableCollection(Of Item)
            Get
                Return selectedItemsSourceField
            End Get
            Set(value As ObservableCollection(Of Item))
                If selectedItemsSourceField IsNot value Then
                    selectedItemsSourceField = value
                    OnPropertyChanged(Function() SelectedItemsSource)
                End If
            End Set
        End Property
        Public Property Items As ObservableCollection(Of Item)
            Get
                Return itemsField
            End Get
            Set(value As ObservableCollection(Of Item))
                If itemsField IsNot value Then
                    itemsField = value
                    OnPropertyChanged(Function() Items)
                End If
            End Set
        End Property
        Private Function GetItems(size As Integer) As ObservableCollection(Of Item)
            Dim result = New ObservableCollection(Of Item)()
            For i = 0 To size - 1
                result.Add(New Item(String.Format("Item {0}", i)))
            Next
            Return result
        End Function
        ' << radlistbox-features-selecteditemssource-block_4-vb
    End Class
End Namespace
