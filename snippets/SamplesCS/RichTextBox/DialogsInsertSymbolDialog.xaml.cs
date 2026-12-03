using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DialogsInsertSymbolDialog : Window
    {
        public DialogsInsertSymbolDialog()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox richTextBox = new RadRichTextBox();

        private void ShowDialogExamples()
        {
// >> radrichtextbox-dialogs-insert-symbol-dialog-block_1-cs
	this.richTextBox.Commands.ShowInsertSymbolWindowCommand.Execute(null);
// << radrichtextbox-dialogs-insert-symbol-dialog-block_1-cs

// >> radrichtextbox-dialogs-insert-symbol-dialog-block_2-cs
	this.richTextBox.ShowInsertSymbolWindow();
// << radrichtextbox-dialogs-insert-symbol-dialog-block_2-cs
        }

    }
}