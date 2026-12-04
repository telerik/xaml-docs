Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.Buttons
    Public Partial Class FeaturesToggleSwitchButton
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radbuttons-features-toggle-switch-button-defining_a_toggle_switch_button_in_code-vb
        Private radToggleSwitchButton As RadToggleSwitchButton = New RadToggleSwitchButton() With {
            .CheckedContent = "ON",
            .UncheckedContent = "OFF"
        }
        ' << radbuttons-features-toggle-switch-button-defining_a_toggle_switch_button_in_code-vb
    End Class
End Namespace
