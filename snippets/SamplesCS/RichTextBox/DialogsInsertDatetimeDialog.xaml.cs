using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DialogsInsertDatetimeDialog : Window
    {
        public DialogsInsertDatetimeDialog()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox richTextBox = new RadRichTextBox();

        private void ShowDialogExamples()
        {
            // >> radrichtextbox-dialogs-insert-datetime-dialog-block_1-cs
            this.richTextBox.Commands.ShowInsertDateTimeDialogCommand.Execute(null);
            // << radrichtextbox-dialogs-insert-datetime-dialog-block_1-cs

            // >> radrichtextbox-dialogs-insert-datetime-dialog-block_2-cs
            this.richTextBox.ShowInsertDateTimeDialog();
            // << radrichtextbox-dialogs-insert-datetime-dialog-block_2-cs
        }

    }
}