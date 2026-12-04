Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Media
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.TileView
    Public Partial Class HowtoChangeTheHeadersBackground
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radtileview-howto-change-the-headers-background-block_11-vb
            DataContext = New MainViewModel()
            ' << radtileview-howto-change-the-headers-background-block_11-vb
        End Sub

        ' >> radtileview-howto-change-the-headers-background-block_7-vb
        Public Class ItemViewModel
            Inherits ViewModelBase
            Private ReadOnly maximizedHeaderBackground As SolidColorBrush
            Private ReadOnly minimizedHeaderBackground As SolidColorBrush
            Private ReadOnly restoredHeaderBackground As SolidColorBrush
            Private headerColorField As SolidColorBrush
            Private currentStateField As TileViewItemState = TileViewItemState.Minimized

            Public Sub New(maximizedHeaderBackground As SolidColorBrush, restoredHeaderBackground As SolidColorBrush, minimizedHeaderBackground As SolidColorBrush)
                Me.maximizedHeaderBackground = maximizedHeaderBackground
                Me.restoredHeaderBackground = restoredHeaderBackground
                Me.minimizedHeaderBackground = minimizedHeaderBackground

                SetColor()
            End Sub

            Public Property Header As String

            Public Property HeaderColor As SolidColorBrush
                Get
                    Return headerColorField
                End Get
                Set(value As SolidColorBrush)
                    If headerColorField IsNot value Then
                        headerColorField = value
                        OnPropertyChanged("HeaderColor")
                    End If
                End Set
            End Property

            Public Property CurrentState As TileViewItemState
                Get
                    Return currentStateField
                End Get
                Set(value As TileViewItemState)
                    If currentStateField <> value Then
                        currentStateField = value
                        OnPropertyChanged("CurrentState")
                        SetColor()
                    End If
                End Set
            End Property

            Private Sub SetColor()
                If CurrentState = TileViewItemState.Maximized Then
                    HeaderColor = maximizedHeaderBackground
                ElseIf CurrentState = TileViewItemState.Minimized Then
                    HeaderColor = minimizedHeaderBackground
                ElseIf CurrentState = TileViewItemState.Restored Then
                    HeaderColor = restoredHeaderBackground
                End If
            End Sub
        End Class
        ' << radtileview-howto-change-the-headers-background-block_7-vb

        ' >> radtileview-howto-change-the-headers-background-block_9-vb
        Public Class MainViewModel
            Public Sub New()
                Items = New ObservableCollection(Of ItemViewModel)()
                GenerateItems()
            End Sub

            Public Property Items As ObservableCollection(Of ItemViewModel)

            Private Sub GenerateItems()
                Dim blue = New SolidColorBrush(Colors.Blue)
                Dim green = New SolidColorBrush(Colors.Green)
                Dim purple = New SolidColorBrush(Colors.Purple)

                Items.Add(New ItemViewModel(blue, green, purple) With {
    .Header = "Item 1",
    .CurrentState = TileViewItemState.Maximized
})
                Items.Add(New ItemViewModel(blue, green, purple) With {
    .Header = "Item 2"
})
                Items.Add(New ItemViewModel(blue, green, purple) With {
    .Header = "Item 3"
})
                Items.Add(New ItemViewModel(blue, green, purple) With {
    .Header = "Item 4"
})
                Items.Add(New ItemViewModel(blue, green, purple) With {
    .Header = "Item 5"
})
            End Sub
        End Class
        ' << radtileview-howto-change-the-headers-background-block_9-vb


    End Class
End Namespace
