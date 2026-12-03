using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DialogsFindReplaceDialog : Window
    {
        public DialogsFindReplaceDialog()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox richTextBox = new RadRichTextBox();

        private void ShowDialogExamples()
        {
            // >> radrichtextbox-dialogs-find-replace-dialog-block_1-cs
            this.richTextBox.Commands.ShowFindReplaceDialogCommand.Execute(null);
            // << radrichtextbox-dialogs-find-replace-dialog-block_1-cs

            // >> radrichtextbox-dialogs-find-replace-dialog-block_2-cs
            this.richTextBox.ShowFindReplaceDialog();
            // << radrichtextbox-dialogs-find-replace-dialog-block_2-cs
        }
    }
}