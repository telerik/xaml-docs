using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DialogsLineNumberingDialog : Window
    {
        public DialogsLineNumberingDialog()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox richTextBox = new RadRichTextBox();

        private void ShowDialogExamples()
        {
            // >> radrichtextbox-dialogs-line-numbering-dialog-block_1-cs
            this.richTextBox.Commands.ShowLineNumberingDialogCommand.Execute(null);
            // << radrichtextbox-dialogs-line-numbering-dialog-block_1-cs

            // >> radrichtextbox-dialogs-line-numbering-dialog-block_2-cs
            this.richTextBox.ShowLineNumberingDialog();
            // << radrichtextbox-dialogs-line-numbering-dialog-block_2-cs
        }

    }
}