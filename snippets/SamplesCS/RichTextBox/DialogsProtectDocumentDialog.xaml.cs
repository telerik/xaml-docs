using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DialogsProtectDocumentDialog : Window
    {
        public DialogsProtectDocumentDialog()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox richTextBox = new RadRichTextBox();

        private void ShowDialogExamples()
        {
// >> radrichtextbox-dialogs-protect-document-dialog-block_1-cs
	this.richTextBox.Commands.ToggleDocumentProtectionCommand.Execute();
	
	this.richTextBox.Commands.ShowChangeEditingPermissionsDialogCommand.Execute(null);
// << radrichtextbox-dialogs-protect-document-dialog-block_1-cs

// >> radrichtextbox-dialogs-protect-document-dialog-block_2-cs
	this.richTextBox.ShowProtectDocumentDialog();
	
	this.richTextBox.ShowChangeEditingPermissionsDialog();
// << radrichtextbox-dialogs-protect-document-dialog-block_2-cs
        }

    }
}