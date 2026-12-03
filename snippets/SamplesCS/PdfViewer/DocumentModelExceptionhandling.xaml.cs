using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.Fixed;
using Telerik.Documents.Fixed.Exceptions;

namespace WpfApplication.SamplesCS.PdfViewer
{
    public partial class DocumentModelExceptionhandling : Window
    {
        public DocumentModelExceptionhandling()
        {
            this.InitializeComponent();
        }
        RadPdfViewer pdfViewer;

        // >> radpdfviewer-document-model-exceptionhandling-block_1-cs
        private void LoadFromUri(object sender, System.Windows.RoutedEventArgs e)
        {
            this.pdfViewer.DocumentSource = new PdfDocumentSource(new System.Uri("PdfViewerDemo;component/SampleData/Sample.pdf", System.UriKind.Relative));
            this.pdfViewer.DocumentSource.DocumentUnhandledException += DocumentSource_DocumentUnhandledException; ;
        }

        private void DocumentSource_DocumentUnhandledException(object sender, Telerik.Documents.Fixed.Model.DocumentUnhandledExceptionEventArgs e)
        {
            NotSupportedFilterException filterException = e.Exception as NotSupportedFilterException;
            if (filterException != null)
            {
                // The document contains a filter which is not supported.
            }
        }
        // << radpdfviewer-document-model-exceptionhandling-block_1-cs

    }
}