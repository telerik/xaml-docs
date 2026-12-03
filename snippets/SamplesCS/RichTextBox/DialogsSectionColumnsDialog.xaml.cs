using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DialogsSectionColumnsDialog : Window
    {
        public DialogsSectionColumnsDialog()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox richTextBox = new RadRichTextBox();

        private void ShowDialogExamples()
        {
            // >> radrichtextbox-dialogs-section-columns-dialog-block_1-cs
            this.richTextBox.Commands.ShowSectionColumnsDialogCommand.Execute(null);
            // << radrichtextbox-dialogs-section-columns-dialog-block_1-cs

            // >> radrichtextbox-dialogs-section-columns-dialog-block_2-cs
            this.richTextBox.ShowSectionColumnsDialog();
            // << radrichtextbox-dialogs-section-columns-dialog-block_2-cs
        }

    }
}