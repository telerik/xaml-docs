Imports System.Windows

Namespace WpfApplication.SamplesCS.MaskedInput
    Public Partial Class FeaturesSelection
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radmaskedinput-features-selection-block_5-vb
        Private Sub radMaskedTextInput_GotFocus(sender As Object, e As RoutedEventArgs)
            Me.radMaskedTextInput.SelectionStart = 2
            Me.radMaskedTextInput.SelectionLength = 2
        End Sub
        ' << radmaskedinput-features-selection-block_5-vb

    End Class
End Namespace
