using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DialogsStylesDialog : Window
    {
        public DialogsStylesDialog()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox richTextBox = new RadRichTextBox();

        private void ShowDialogExamples()
        {
            // >> radrichtextbox-dialogs-styles-dialog-block_1-cs
            this.richTextBox.Commands.ShowManageStylesDialogCommand.Execute(null);
            // << radrichtextbox-dialogs-styles-dialog-block_1-cs

            // >> radrichtextbox-dialogs-styles-dialog-block_2-cs
            this.richTextBox.ShowManageStylesDialog();
            // << radrichtextbox-dialogs-styles-dialog-block_2-cs
        }

    }
}