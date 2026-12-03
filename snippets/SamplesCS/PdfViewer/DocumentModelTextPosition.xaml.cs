using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.Fixed.Model;
using Telerik.Windows.Documents.Fixed.Text;

namespace WpfApplication.SamplesCS.PdfViewer
{
    public partial class DocumentModelTextPosition : Window
    {
        RadPdfViewer pdfViewer;
        public DocumentModelTextPosition()
        {
            this.InitializeComponent();
            // >> radpdfviewer-document-model-text-position-block_3-cs
            this.pdfViewer.Document.CaretPosition.MoveToEndOfDocument();
            // << radpdfviewer-document-model-text-position-block_3-cs
        }

        // >> radpdfviewer-document-model-text-position-block_1-cs
        public TextPosition(RadFixedDocument document) { }
        public TextPosition(RadFixedPage page) { }
        public TextPosition(RadFixedPage page, int index) { }
        public TextPosition(TextPosition position) { }
        // << radpdfviewer-document-model-text-position-block_1-cs

        // >> radpdfviewer-document-model-text-position-block_2-cs
        public bool MoveToNextPosition() { }
        public bool MoveToPreviousPosition() { }
        public bool MoveToPosition(TextPosition position) { }
        public bool MoveToNextWord() { }
        public bool MoveToPreviousWord() { }
        public bool MoveToCurrentWordStart() { }
        public bool MoveToCurrentWordEnd() { }
        public bool MoveToLineStart() { }
        public bool MoveToLineEnd() { }
        public bool MoveLineUp() { }
        public bool MoveLineDown() { }
        public bool MoveToStartOfDocument() { }
        public bool MoveToEndOfDocument() { }
        // << radpdfviewer-document-model-text-position-block_2-cs
    }
}