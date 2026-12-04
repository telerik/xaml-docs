Imports System.Windows
Imports Telerik.Windows.Controls.FixedDocumentViewersUI.Dialogs
Imports Telerik.Windows.Documents.Commands
Imports Telerik.Documents.Fixed.Model.DigitalSignatures
Imports Telerik.Documents.Fixed.Model.InteractiveForms
Imports Telerik.Windows.Documents.Fixed.UI.Extensibility

Namespace WpfApplication.SamplesCS.PdfViewer
    Public Partial Class DigitalSignature
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpdfviewer-digital-signature-block_1-vb
            Call ExtensibilityManager.RegisterSignSignatureDialog(New SignSignatureDialog())
            ' << radpdfviewer-digital-signature-block_1-vb

            ' >> radpdfviewer-digital-signature-block_4-vb

            Call ExtensibilityManager.RegisterSignaturePropertiesDialog(New SignaturePropertiesDialog())
            ' << radpdfviewer-digital-signature-block_4-vb

            ' >> radpdfviewer-digital-signature-block_6-vb

            Dim context As ShowSignaturePropertiesDialogCommandContext = New ShowSignaturePropertiesDialogCommandContext()
            context.SignatureField = TryCast(Me.pdfViewer.Document.AcroForm.FormFields.Where(Function(sf) sf.FieldType = FormFieldType.Signature).First(), SignatureField)
            Me.pdfViewer.CommandDescriptors.ShowSignaturePropertiesDialogCommandDescriptor.Command.Execute(context)
            ' << radpdfviewer-digital-signature-block_6-vb

            ' >> radpdfviewer-digital-signature-block_7-vb

            Dim validationStatus As String

            ' For simplicity, the example handles only the first signature.
            Dim firstSignatureField As SignatureField = TryCast(Me.pdfViewer.Document.AcroForm.FormFields.FirstOrDefault(Function(field) field.FieldType = FormFieldType.Signature), SignatureField)
            If firstSignatureField IsNot Nothing AndAlso firstSignatureField.Signature IsNot Nothing Then
                Dim validationResult As SignatureValidationResult
                If firstSignatureField.Signature.TryValidate(validationResult) Then
                    If Not validationResult.IsDocumentModified Then
                        If validationResult.IsCertificateValid Then
                            validationStatus = "Valid"
                        Else
                            validationStatus = "Unknown"
                        End If
                    Else
                        validationStatus = "Invalid"
                    End If
                Else
                    validationStatus = "Invalid"
                End If
            Else
                validationStatus = "None"
            End If
            ' << radpdfviewer-digital-signature-block_7-vb
        End Sub



    End Class
End Namespace
