using System.Linq;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.FixedDocumentViewersUI.Dialogs;
using Telerik.Windows.Documents.Commands;
using Telerik.Documents.Fixed.Model.DigitalSignatures;
using Telerik.Documents.Fixed.Model.InteractiveForms;
using Telerik.Windows.Documents.Fixed.UI.Extensibility;

namespace WpfApplication.SamplesCS.PdfViewer
{
    public partial class DigitalSignature : Window
    {
        public DigitalSignature()
        {
            this.InitializeComponent();
            // >> radpdfviewer-digital-signature-block_1-cs
            ExtensibilityManager.RegisterSignSignatureDialog(new SignSignatureDialog());
            // << radpdfviewer-digital-signature-block_1-cs

            // >> radpdfviewer-digital-signature-block_4-cs

            ExtensibilityManager.RegisterSignaturePropertiesDialog(new SignaturePropertiesDialog());
            // << radpdfviewer-digital-signature-block_4-cs

            // >> radpdfviewer-digital-signature-block_6-cs

            ShowSignaturePropertiesDialogCommandContext context = new ShowSignaturePropertiesDialogCommandContext();
            context.SignatureField = this.pdfViewer.Document.AcroForm.FormFields.Where(sf => sf.FieldType == FormFieldType.Signature).First() as SignatureField;
            this.pdfViewer.CommandDescriptors.ShowSignaturePropertiesDialogCommandDescriptor.Command.Execute(context);
            // << radpdfviewer-digital-signature-block_6-cs

            // >> radpdfviewer-digital-signature-block_7-cs

            string validationStatus;

            // For simplicity, the example handles only the first signature.
            SignatureField firstSignatureField = this.pdfViewer.Document.AcroForm.FormFields.FirstOrDefault(field => field.FieldType == FormFieldType.Signature) as SignatureField;
            if (firstSignatureField != null && firstSignatureField.Signature != null)
            {
                SignatureValidationResult validationResult;
                if (firstSignatureField.Signature.TryValidate(out validationResult))
                {
                    if (!validationResult.IsDocumentModified)
                    {
                        if (validationResult.IsCertificateValid)
                        {
                            validationStatus = "Valid";
                        }
                        else
                        {
                            validationStatus = "Unknown";
                        }
                    }
                    else
                    {
                        validationStatus = "Invalid";
                    }
                }
                else
                {
                    validationStatus = "Invalid";
                }
            }
            else
            {
                validationStatus = "None";
            }
            // << radpdfviewer-digital-signature-block_7-cs
        }



    }
}