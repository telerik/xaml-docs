Imports System.Windows

Namespace WpfApplication.SamplesCS.Carousel
    Public Partial Class UsingRadcarouselpanelEvents
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radcarousel-using-radcarouselpanel-events-block_2-vb
        Private Sub MyCarousel_SelectedIsTopItem(sender As Object, e As RoutedEventArgs)
        End Sub

        Private Sub RadCarouselPanel_TopContainerChanged(sender As Object, e As RoutedEventArgs)
        End Sub

        Private Sub RadCarouselPanel_IsAnimatingChanged(sender As Object, e As RoutedEventArgs)
        End Sub
        ' << radcarousel-using-radcarouselpanel-events-block_2-vb
    End Class
End Namespace
