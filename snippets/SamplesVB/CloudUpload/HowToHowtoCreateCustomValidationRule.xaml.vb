Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.CloudUpload
    Public Partial Class HowToHowtoCreateCustomValidationRule
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> radcloudupload-how-to-howto-create-custom-validation-rule-block_1-vb
    Public Class MyValidationRule
        Inherits ValidationRule
        Public Overrides Function Validate(value As Object, cultureInfo As CultureInfo) As ValidationResult
            Dim fileName = CStr(value)
            If fileName.Contains("_") Then
                Return New ValidationResult(False, "You can not upload files containing underscore ('_') in their name.")
            End If
            Return New ValidationResult(True, Nothing)
        End Function
    End Class
    ' << radcloudupload-how-to-howto-create-custom-validation-rule-block_1-vb
End Namespace
