using System;
using System.IO;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Documents.Fixed.Model;
using Telerik.Documents.Fixed.Model.Editing;

namespace WpfApplication.SamplesCS.PdfViewer
{
    public partial class DocumentModelRadfixeddocument : Window
    {
        RadPdfViewer pdfViewer;
        public DocumentModelRadfixeddocument()
        {
            this.InitializeComponent();
            // >> radpdfviewer-document-model-radfixeddocument-block_2-cs

            Stream stream = System.Windows.Application.GetResourceStream(new Uri("PdfViewerDemo;component/SampleData/test.pdf", UriKind.Relative)).Stream;

            Telerik.Documents.Fixed.FormatProviders.Pdf.PdfFormatProvider pdfFormatProvider = new Telerik.Documents.Fixed.FormatProviders.Pdf.PdfFormatProvider();
            pdfFormatProvider.ImportSettings = Telerik.Documents.Fixed.FormatProviders.Pdf.Import.PdfImportSettings.ReadOnDemand;

            RadFixedDocument document = pdfFormatProvider.Import(stream, null);
            this.pdfViewer.Document = document;
            // << radpdfviewer-document-model-radfixeddocument-block_2-cs
        }
        void Test1()
        {
            // >> radpdfviewer-document-model-radfixeddocument-block_1-cs
            RadFixedDocument document = new RadFixedDocument();
            using (RadFixedDocumentEditor editor = new RadFixedDocumentEditor(document))
            {
                editor.InsertRun("Hello PDF!");
            }

            this.pdfViewer.Document = document;
            // << radpdfviewer-document-model-radfixeddocument-block_1-cs
        }




    }
}