using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesRaddocumenteditor : Window
    {
        public FeaturesRaddocumenteditor()
        {
            this.InitializeComponent();
        }

        private void InsertTableRows(RadDocument document)
        {
            // >> radrichtextbox-features-raddocumenteditor-block_1-cs
            RadDocumentEditor documentEditor = new RadDocumentEditor(document);
            // << radrichtextbox-features-raddocumenteditor-block_1-cs

            // >> radrichtextbox-features-raddocumenteditor-block_3-cs
            documentEditor.BeginUndoGroup();

            if (documentEditor.Document.CaretPosition.IsPositionInsideTable)
            {
                documentEditor.InsertTableRow();
                documentEditor.InsertTableRow();
                documentEditor.InsertTableRow();
                documentEditor.Document.Selection.Clear();
            }

            documentEditor.EndUndoGroup("Insert three table rows");
            // << radrichtextbox-features-raddocumenteditor-block_3-cs

            // >> radrichtextbox-features-raddocumenteditor-block_5-cs
            documentEditor.BeginUndoGroup();

            if (documentEditor.Document.CaretPosition.IsPositionInsideTable)
            {
                documentEditor.InsertTableRow();
                documentEditor.InsertTableRow();
                documentEditor.InsertTableRow();
                documentEditor.Document.Selection.Clear();
            }

            documentEditor.CancelUndoGroup();
            // << radrichtextbox-features-raddocumenteditor-block_5-cs
        }

    }
}