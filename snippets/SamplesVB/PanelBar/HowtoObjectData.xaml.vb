Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.PanelBar
    Public Partial Class HowtoObjectData
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radpanelbar-howto-object-data-block_2-vb
            Dim myListDataSource As List(Of String) = New List(Of String)()
            myListDataSource.Add("Item 1")
            myListDataSource.Add("Item 2")
            myListDataSource.Add("Item 3")

            DataContext = myListDataSource
            ' << radpanelbar-howto-object-data-block_2-vb
        End Sub



        ' >> radpanelbar-howto-object-data-block_4-vb
        Public Class SampleItem
            Inherits ViewModelBase
            Private textField As String
            Private itemsField As ObservableCollection(Of SampleItem)

            Public Property Text As String
                Get
                    Return textField
                End Get

                Set(value As String)
                    If Not Equals(textField, value) Then
                        textField = value
                        OnPropertyChanged("Text")
                    End If
                End Set
            End Property

            Public Property Items As ObservableCollection(Of SampleItem)
                Get
                    Return itemsField
                End Get

                Set(value As ObservableCollection(Of SampleItem))
                    If itemsField IsNot value Then
                        itemsField = value
                        OnPropertyChanged("Items")
                    End If
                End Set
            End Property
        End Class
        Public Sub SetDataContext()
            Dim source = New ObservableCollection(Of SampleItem)()
            For i = 1 To 3
                Dim secondLevelItems = New ObservableCollection(Of SampleItem)() From {
                    New SampleItem() With {
                        .Text = "Second level " & i.ToString()
                    }
                }
                source.Add(New SampleItem() With {
                    .Text = "First level " & i.ToString(),
                    .Items = secondLevelItems
                })
            Next

            DataContext = source
        End Sub
        ' << radpanelbar-howto-object-data-block_4-vb

    End Class
End Namespace
