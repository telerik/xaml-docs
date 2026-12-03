using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DialogsFontPropertiesDialog : Window
    {
        public DialogsFontPropertiesDialog()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox richTextBox = new RadRichTextBox();

        private void ShowDialogExamples()
        {
// >> radrichtextbox-dialogs-font-properties-dialog-block_1-cs
	this.richTextBox.Commands.ShowFontPropertiesDialogCommand.Execute(null);
// << radrichtextbox-dialogs-font-properties-dialog-block_1-cs

// >> radrichtextbox-dialogs-font-properties-dialog-block_2-cs
	this.richTextBox.ShowFontPropertiesDialog();
// << radrichtextbox-dialogs-font-properties-dialog-block_2-cs
        }

    }
}