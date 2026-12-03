Imports System.Windows

Namespace WpfApplication.SamplesCS.Carousel
    Public Partial Class HowToChangeScrollButtons
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radcarousel-how-to-change-scroll-buttons-block_2-vb
        Private Sub pageDownButton_Click(sender As Object, e As RoutedEventArgs)
            Me.RadCarousel1.FindCarouselPanel().PageDown()
        End Sub
        Private Sub pageLeftButton_Click(sender As Object, e As RoutedEventArgs)
            Me.RadCarousel1.FindCarouselPanel().MoveBy(-1)
        End Sub
        Private Sub pageRightButton_Click(sender As Object, e As RoutedEventArgs)
            Me.RadCarousel1.FindCarouselPanel().MoveBy(1)
        End Sub
        Private Sub pageUpButton_Click(sender As Object, e As RoutedEventArgs)
            Me.RadCarousel1.FindCarouselPanel().PageUp()
        End Sub
        ' << radcarousel-how-to-change-scroll-buttons-block_2-vb
    End Class
End Namespace
