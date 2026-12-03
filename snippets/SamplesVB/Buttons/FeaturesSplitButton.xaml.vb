Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.Buttons
    Public Partial Class FeaturesSplitButton
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radbuttons-features-split-button-defining_a_button_in_code-vb
        Private radSplitButton As RadSplitButton = New RadSplitButton() With {
            .Content = "Click Me!"
        }
        ' << radbuttons-features-split-button-defining_a_button_in_code-vb
    End Class
End Namespace
