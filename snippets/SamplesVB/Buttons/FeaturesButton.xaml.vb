Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.Buttons
    Public Partial Class FeaturesButton
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radbuttons-features-button-block_2-vb
        Private radButton As RadButton = New RadButton() With {
            .Content = "Click Me!"
        }
        ' << radbuttons-features-button-block_2-vb

        ' >> radbuttons-features-button-block_4-vb
        Private Sub RadButton_Click(sender As Object, e As RoutedEventArgs)
            'implement your logic here
        End Sub
        ' << radbuttons-features-button-block_4-vb
    End Class
End Namespace
