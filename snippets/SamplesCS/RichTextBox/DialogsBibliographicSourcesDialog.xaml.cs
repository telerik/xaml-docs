using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DialogsBibliographicSourcesDialog : Window
    {
        public DialogsBibliographicSourcesDialog()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox richTextBox = new RadRichTextBox();

        private void ShowDialogExamples()
        {
// >> radrichtextbox-dialogs-bibliographic-sources-dialog-block_1-cs
	this.richTextBox.Commands.ShowManageBibliographicSourcesDialogCommand.Execute(null);
// << radrichtextbox-dialogs-bibliographic-sources-dialog-block_1-cs

// >> radrichtextbox-dialogs-bibliographic-sources-dialog-block_2-cs
	this.richTextBox.ShowAddNewBibliographicSourceDialog();
// << radrichtextbox-dialogs-bibliographic-sources-dialog-block_2-cs
        }

    }
}