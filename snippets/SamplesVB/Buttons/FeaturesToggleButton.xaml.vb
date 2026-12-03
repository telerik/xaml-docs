Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.Buttons
    Public Partial Class FeaturesToggleButton
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radbuttons-features-toggle-button-example_2_defining_a_button_in_code-vb
        Private radToggleButton As RadToggleButton = New RadToggleButton() With {
            .Content = "Toggle Me!"
        }
        ' << radbuttons-features-toggle-button-example_2_defining_a_button_in_code-vb

        ' >> radbuttons-features-toggle-button-example_4_defining_a_checked_event_handler-vb
        Private Sub RadToggleButton_Checked(sender As Object, e As RoutedEventArgs)
            'implement your logic here
        End Sub
        ' << radbuttons-features-toggle-button-example_4_defining_a_checked_event_handler-vb
    End Class
End Namespace
