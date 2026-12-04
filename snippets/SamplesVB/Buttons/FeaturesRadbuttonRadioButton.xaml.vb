Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.Buttons
    Public Partial Class FeaturesRadbuttonRadioButton
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radbuttons-features-radbutton-radio-button-example_2_defining_a_button_in_code-vb
        Private radRadioButton As RadRadioButton = New RadRadioButton() With {
            .Content = "Radio Item"
        }
        ' << radbuttons-features-radbutton-radio-button-example_2_defining_a_button_in_code-vb

        ' >> radbuttons-features-radbutton-radio-button-example_2_defining_a_button_in_code-vb
        Private Sub RadRadioButton_Checked(sender As Object, e As RoutedEventArgs)
            'implement your logic here
        End Sub
        ' << radbuttons-features-radbutton-radio-button-example_2_defining_a_button_in_code-vb
    End Class
End Namespace
