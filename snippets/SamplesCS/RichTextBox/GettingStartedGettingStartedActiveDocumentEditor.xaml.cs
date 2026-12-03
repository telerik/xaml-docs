using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class GettingStartedGettingStartedActiveDocumentEditor : Window
    {
        public GettingStartedGettingStartedActiveDocumentEditor()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox radRichTextBox = new RadRichTextBox();

        private void GetActiveEditor()
        {
        // >> radrichtextbox-getting-started-getting-started-active-document-editor-block_1-cs
        IDocumentEditor activeEditor = radRichTextBox.ActiveDocumentEditor;
        // << radrichtextbox-getting-started-getting-started-active-document-editor-block_1-cs
        }

        // >> radrichtextbox-getting-started-getting-started-active-document-editor-block_2-cs
        private void Rtb_ActiveDocumentEditorChanged(object sender, Telerik.Windows.Documents.UI.ActiveDocumentEditorChangedEventArgs e)
        {
            var richTextBox = (RadRichTextBox)sender;
            if (e.DocumentEditorType == Telerik.Windows.Documents.UI.DocumentEditorType.Header)
            {
                RadRichTextBox activeEditor = (RadRichTextBox)richTextBox.ActiveDocumentEditor;
                activeEditor.CommandExecuting += ActiveEditor_CommandExecuting;
            }
        }

        private void ActiveEditor_CommandExecuting(object sender, Telerik.Windows.Documents.RichTextBoxCommands.CommandExecutingEventArgs e)
        {
        }
        // << radrichtextbox-getting-started-getting-started-active-document-editor-block_2-cs

    }
}