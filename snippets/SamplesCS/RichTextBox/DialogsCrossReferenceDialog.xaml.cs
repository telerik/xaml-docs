using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DialogsCrossReferenceDialog : Window
    {
        public DialogsCrossReferenceDialog()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox richTextBox = new RadRichTextBox();

        private void ShowDialogExamples()
        {
// >> radrichtextbox-dialogs-cross-reference-dialog-block_1-cs
	this.richTextBox.Commands.ShowInsertCrossReferenceWindowCommand.Execute(null);
// << radrichtextbox-dialogs-cross-reference-dialog-block_1-cs

// >> radrichtextbox-dialogs-cross-reference-dialog-block_2-cs
	this.richTextBox.ShowInsertCrossReferenceWindow();
// << radrichtextbox-dialogs-cross-reference-dialog-block_2-cs
        }

    }
}