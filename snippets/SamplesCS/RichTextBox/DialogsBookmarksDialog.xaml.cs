using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DialogsBookmarksDialog : Window
    {
        public DialogsBookmarksDialog()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox richTextBox = new RadRichTextBox();

        private void ShowDialogExamples()
        {
// >> radrichtextbox-dialogs-bookmarks-dialog-block_1-cs
	this.richTextBox.Commands.ShowManageBookmarksDialogCommand.Execute(null);
// << radrichtextbox-dialogs-bookmarks-dialog-block_1-cs

// >> radrichtextbox-dialogs-bookmarks-dialog-block_2-cs
	this.richTextBox.ShowManageBookmarksDialog();
// << radrichtextbox-dialogs-bookmarks-dialog-block_2-cs
        }

    }
}