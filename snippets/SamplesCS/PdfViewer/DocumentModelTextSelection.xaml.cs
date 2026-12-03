using System;
using System.Windows;
using Telerik.Documents.Fixed.Text;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.PdfViewer
{
    public partial class DocumentModelTextSelection : Window
    {
        RadPdfViewer pdfViewer;
        public DocumentModelTextSelection()
        {
            this.InitializeComponent();
            // >> radpdfviewer-document-model-text-selection-block_1-cs
            this.pdfViewer.Mode = Telerik.Windows.Documents.Fixed.UI.FixedDocumentViewerMode.TextSelection;
            // << radpdfviewer-document-model-text-selection-block_1-cs

            // >> radpdfviewer-document-model-text-selection-block_2-cs
            TextPosition start = new TextPosition(this.pdfViewer.Document.CaretPosition);
            start.MoveToCurrentWordStart();
            TextPosition end = new TextPosition(this.pdfViewer.Document.CaretPosition);
            end.MoveToCurrentWordEnd();
            this.pdfViewer.Document.Selection.SetSelection(start, end);
            MessageBox.Show(this.pdfViewer.Document.Selection.GetSelectedText());
            // << radpdfviewer-document-model-text-selection-block_2-cs

            // >> radpdfviewer-document-model-text-selection-block_3-cs
            this.pdfViewer.Document.Selection.SelectionChanged += Selection_SelectionChanged;
            // << radpdfviewer-document-model-text-selection-block_3-cs
        }

        private void Selection_SelectionChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }
    }
}