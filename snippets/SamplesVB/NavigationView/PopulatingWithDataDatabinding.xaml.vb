Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.NavigationView
    Public Partial Class PopulatingWithDataDatabinding
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radnavigationview-populating-with-data-databinding-block_1-vb
        Public Class NavigationItemModel
            Public Property Title As String
            Public Property IconGlyph As String
        End Class

        Public Class MainViewModel
            Private ReadOnly glyphStrings As String() = New String() {"&#xe501;", "&#xe13d;", "&#xe500;"}

            Public Property Items As ObservableCollection(Of NavigationItemModel)


            Public Sub New()
                Items = New ObservableCollection(Of NavigationItemModel)()

                For i = 1 To 3
                    Dim glyphString = glyphStrings(i - 1)
                    Items.Add(New NavigationItemModel() With {
                        .Title = "Item " & i.ToString(),
                        .IconGlyph = glyphString
                    })
                Next
            End Sub
        End Class
        ' << radnavigationview-populating-with-data-databinding-block_1-vb

    End Class
End Namespace
