using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DialogsSpellCheckingDialog : Window
    {
        public DialogsSpellCheckingDialog()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox richTextBox = new RadRichTextBox();

        private void ShowDialogExamples()
        {
            // >> radrichtextbox-dialogs-spell-checking-dialog-block_1-cs
            this.richTextBox.Commands.ShowSpellCheckingDialogCommand.Execute(null);
            // << radrichtextbox-dialogs-spell-checking-dialog-block_1-cs

            // >> radrichtextbox-dialogs-spell-checking-dialog-block_2-cs
            this.richTextBox.ShowSpellCheckingDialog();
            // << radrichtextbox-dialogs-spell-checking-dialog-block_2-cs
        }

    }
}