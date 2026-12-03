using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesHistory : Window
    {
        public FeaturesHistory()
        {
            this.InitializeComponent();
        }

        private readonly RadRichTextBox radRichTextBox = new RadRichTextBox();

        private void ConfigureHistory()
        {
            // >> radrichtextbox-features-history-block_1-cs
            this.radRichTextBox.Document.History.IsEnabled = false;
            // << radrichtextbox-features-history-block_1-cs

            // >> radrichtextbox-features-history-block_3-cs
            this.radRichTextBox.Document.History.Clear();
            // << radrichtextbox-features-history-block_3-cs
        }

        // >> radrichtextbox-features-history-block_5-cs
        private void UndoAction()
        {
            this.radRichTextBox.Undo();
        }
        private void RedoAction()
        {
            this.radRichTextBox.Redo();
        }
        // << radrichtextbox-features-history-block_5-cs

        private void SetHistoryDepth()
        {
            // >> radrichtextbox-features-history-block_7-cs
            this.radRichTextBox.Document.History.Depth = 500;
            // << radrichtextbox-features-history-block_7-cs
        }

        private void InsertRowsInUndoGroup(RadDocumentEditor documentEditor)
        {
            // >> radrichtextbox-features-history-block_9-cs
            documentEditor.BeginUndoGroup();

            if (documentEditor.Document.CaretPosition.IsPositionInsideTable)
            {
                documentEditor.InsertTableRow();
                documentEditor.InsertTableRow();
                documentEditor.InsertTableRow();
                documentEditor.Document.Selection.Clear();
            }

            documentEditor.EndUndoGroup("Insert three table rows");
            // << radrichtextbox-features-history-block_9-cs
        }

        private void CancelRowInsertionUndoGroup(RadDocumentEditor documentEditor)
        {
            // >> radrichtextbox-features-history-block_11-cs
            documentEditor.BeginUndoGroup();

            if (documentEditor.Document.CaretPosition.IsPositionInsideTable)
            {
                documentEditor.InsertTableRow();
                documentEditor.InsertTableRow();
                documentEditor.InsertTableRow();
                documentEditor.Document.Selection.Clear();
            }

            documentEditor.CancelUndoGroup();
            // << radrichtextbox-features-history-block_11-cs
        }
    }
}