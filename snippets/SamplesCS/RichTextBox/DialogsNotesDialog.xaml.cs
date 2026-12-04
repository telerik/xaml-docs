using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DialogsNotesDialog : Window
    {
        public DialogsNotesDialog()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox richTextBox = new RadRichTextBox();

        private void ShowDialogExamples()
        {
            // >> radrichtextbox-dialogs-notes-dialog-block_1-cs
            this.richTextBox.Commands.ShowNotesDialogCommand.Execute(null);
            // << radrichtextbox-dialogs-notes-dialog-block_1-cs

            // >> radrichtextbox-dialogs-notes-dialog-block_2-cs
            this.richTextBox.ShowNotesDialog();
            // << radrichtextbox-dialogs-notes-dialog-block_2-cs
        }

    }
}