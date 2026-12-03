Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.NavigationView
    Public Partial Class HowToScrollintoview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radnavigationview-how-to-scrollintoview-block_1-vb
        Public Class NavigationItemModel
            Public Property Title As String
        End Class

        Public Class MainViewModel
            Public Property Items As ObservableCollection(Of NavigationItemModel)

            Public Sub New()
                Items = New ObservableCollection(Of NavigationItemModel)()

                For i = 1 To 50
                    Items.Add(New NavigationItemModel() With {
                        .Title = "Item " & i.ToString()
                    })
                Next
            End Sub
        End Class
        ' << radnavigationview-how-to-scrollintoview-block_1-vb

        ' >> radnavigationview-how-to-scrollintoview-block_3-vb
        Private Sub ScrollItemIntoView(sender As Object, e As RoutedEventArgs)
            'this.navigationView.ScrollIntoView(this.navigationView.Items[15]);
            Me.navigationView.ScrollIntoView(15)
        End Sub
        ' << radnavigationview-how-to-scrollintoview-block_3-vb

    End Class
End Namespace
