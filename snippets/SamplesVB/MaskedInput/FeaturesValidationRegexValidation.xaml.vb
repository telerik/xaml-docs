Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.MaskedInput
Imports System.Windows

Namespace WpfApplication.SamplesCS.MaskedInput
    Public Partial Class FeaturesValidationRegexValidation
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private maskedTextInput As RadMaskedTextInput = New RadMaskedTextInput()

        Private Sub Block4Method()
            ' >> radmaskedinput-features-validation-regex-validation-block_4-vb
            maskedTextInput.ValidationRegex = ValidationHelper.Email
            ' << radmaskedinput-features-validation-regex-validation-block_4-vb
        End Sub

    End Class
End Namespace
