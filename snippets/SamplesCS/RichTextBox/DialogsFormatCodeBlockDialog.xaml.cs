using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DialogsFormatCodeBlockDialog : Window
    {
        public DialogsFormatCodeBlockDialog()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox richTextBox = new RadRichTextBox();

        private void ShowDialogExamples()
        {
// >> radrichtextbox-dialogs-format-code-block-dialog-block_1-cs
	this.richTextBox.Commands.ShowCodeFormattingDialogCommand.Execute(null);
// << radrichtextbox-dialogs-format-code-block-dialog-block_1-cs

// >> radrichtextbox-dialogs-format-code-block-dialog-block_2-cs
	this.richTextBox.ShowCodeFormattingDialog();
// << radrichtextbox-dialogs-format-code-block-dialog-block_2-cs
        }

    }
}