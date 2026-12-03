using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DialogsInsertCaptionDialog : Window
    {
        public DialogsInsertCaptionDialog()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox richTextBox = new RadRichTextBox();

        private void ShowDialogExamples()
        {
// >> radrichtextbox-dialogs-insert-caption-dialog-block_1-cs
	this.richTextBox.Commands.ShowInsertCaptionDialogCommand.Execute(null);
// << radrichtextbox-dialogs-insert-caption-dialog-block_1-cs

// >> radrichtextbox-dialogs-insert-caption-dialog-block_2-cs
	this.richTextBox.ShowInsertCaptionDialog();
// << radrichtextbox-dialogs-insert-caption-dialog-block_2-cs
        }

    }
}