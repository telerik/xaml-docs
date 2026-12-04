using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DialogsHyperlinkDialog : Window
    {
        public DialogsHyperlinkDialog()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox richTextBox = new RadRichTextBox();

        private void ShowDialogExamples()
        {
            // >> radrichtextbox-dialogs-hyperlink-dialog-block_1-cs
            this.richTextBox.Commands.ShowInsertHyperlinkDialogCommand.Execute(null);
            // << radrichtextbox-dialogs-hyperlink-dialog-block_1-cs

            // >> radrichtextbox-dialogs-hyperlink-dialog-block_2-cs
            this.richTextBox.ShowInsertHyperlinkDialog();
            // << radrichtextbox-dialogs-hyperlink-dialog-block_2-cs
        }

    }
}