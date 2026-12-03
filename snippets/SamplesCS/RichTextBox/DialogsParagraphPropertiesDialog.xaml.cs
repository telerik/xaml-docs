using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DialogsParagraphPropertiesDialog : Window
    {
        public DialogsParagraphPropertiesDialog()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox richTextBox = new RadRichTextBox();

        private void ShowDialogExamples()
        {
            // >> radrichtextbox-dialogs-paragraph-properties-dialog-block_1-cs
            this.richTextBox.Commands.ShowParagraphPropertiesDialogCommand.Execute(null);
            // << radrichtextbox-dialogs-paragraph-properties-dialog-block_1-cs

            // >> radrichtextbox-dialogs-paragraph-properties-dialog-block_2-cs
            this.richTextBox.ShowParagraphPropertiesDialog();
            // << radrichtextbox-dialogs-paragraph-properties-dialog-block_2-cs
        }

    }
}