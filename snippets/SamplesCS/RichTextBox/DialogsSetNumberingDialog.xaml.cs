using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DialogsSetNumberingDialog : Window
    {
        public DialogsSetNumberingDialog()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox richTextBox = new RadRichTextBox();

        private void ShowDialogExamples()
        {
            // >> radrichtextbox-dialogs-set-numbering-dialog-block_1-cs
            this.richTextBox.Commands.ShowSetNumberingValueDialogCommand.Execute(null);
            // << radrichtextbox-dialogs-set-numbering-dialog-block_1-cs

            // >> radrichtextbox-dialogs-set-numbering-dialog-block_2-cs
            this.richTextBox.ShowSetNumberingValueDialog();
            // << radrichtextbox-dialogs-set-numbering-dialog-block_2-cs
        }

    }
}