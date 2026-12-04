using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DialogsFloatingBlockDialog : Window
    {
        public DialogsFloatingBlockDialog()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox richTextBox = new RadRichTextBox();

        private void ShowDialogExamples()
        {
// >> radrichtextbox-dialogs-floating-block-dialog-block_1-cs
	this.richTextBox.Commands.ShowFloatingBlockPropertiesDialogCommand.Execute(null);
// << radrichtextbox-dialogs-floating-block-dialog-block_1-cs

// >> radrichtextbox-dialogs-floating-block-dialog-block_2-cs
	this.richTextBox.ShowFloatingBlockPropertiesDialog();
// << radrichtextbox-dialogs-floating-block-dialog-block_2-cs
        }

    }
}