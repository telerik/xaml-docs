Imports System.Windows

Namespace WpfApplication.SamplesCS.Book
    Public Partial Class FeaturesNavigating
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radbook-features-navigating-block_2-vb
        Private Sub NextButton_Click(sender As Object, e As RoutedEventArgs)
            Me.radBook1.RightPageIndex += 2
        End Sub
        ' << radbook-features-navigating-block_2-vb
    End Class
End Namespace
