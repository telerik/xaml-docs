using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DialogsInsertTocDialog : Window
    {
        public DialogsInsertTocDialog()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox richTextBox = new RadRichTextBox();

        private void ShowDialogExamples()
        {
// >> radrichtextbox-dialogs-insert-toc-dialog-block_1-cs
	this.richTextBox.Commands.ShowInsertTableOfContentsDialogCommand.Execute(null);
// << radrichtextbox-dialogs-insert-toc-dialog-block_1-cs

// >> radrichtextbox-dialogs-insert-toc-dialog-block_2-cs
	this.richTextBox.ShowInsertTableOfContentsDialog();
// << radrichtextbox-dialogs-insert-toc-dialog-block_2-cs
        }

    }
}