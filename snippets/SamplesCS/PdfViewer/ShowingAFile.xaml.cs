using System;
using System.IO;
using System.Windows;
using Telerik.Documents.Fixed.FormatProviders.Pdf;
using Telerik.Documents.Fixed.FormatProviders.Pdf.Import;
using Telerik.Documents.Fixed.Model;
using Telerik.Windows.Controls;
using Telerik.Windows.Documents.Fixed;

namespace WpfApplication.SamplesCS.PdfViewer
{
    public partial class ShowingAFile : Window
    {
        public ShowingAFile()
        {
            this.InitializeComponent();
            // >> radpdfviewer-showing-a-file-block_5-cs

            string pdfFilePath = "Sample.pdf";
            MemoryStream stream = new MemoryStream();

            using (Stream input = File.OpenRead(pdfFilePath))
            {
                input.CopyTo(stream);
            }

            PdfFormatProvider provider = new PdfFormatProvider();
            provider.ImportSettings = PdfImportSettings.ReadOnDemand;
            RadFixedDocument doc = provider.Import(stream, null);
            this.pdfViewer.Document = doc;
            // << radpdfviewer-showing-a-file-block_5-cs
        }

        // >> radpdfviewer-showing-a-file-block_3-cs

        private void LoadFromStream(object sender, System.Windows.RoutedEventArgs e)
        {
            Stream str = Application.GetResourceStream(new System.Uri("PdfViewerDemo;component/SampleData/Sample.pdf", System.UriKind.Relative)).Stream;
            this.pdfViewer.DocumentSource = new PdfDocumentSource(str);
        }
        // << radpdfviewer-showing-a-file-block_3-cs

        // >> radpdfviewer-showing-a-file-block_4-cs

        private void LoadFromUri(object sender, System.Windows.RoutedEventArgs e)
        {
            this.pdfViewer.DocumentSource = new PdfDocumentSource(new System.Uri("PdfViewerDemo;component/SampleData/Sample.pdf", System.UriKind.Relative));
        }
        // << radpdfviewer-showing-a-file-block_4-cs



        // >> radpdfviewer-showing-a-file-block_8-cs
        public class Context
        {
            public string Source { get; set; } // the type here can be also Uri or Stream
        }
        // << radpdfviewer-showing-a-file-block_8-cs
        void test4()
        {
            // >> radpdfviewer-showing-a-file-block_10-cs
            this.pdfViewer.DefaultImportSettings = PdfImportSettings.ReadOnDemand;
            // << radpdfviewer-showing-a-file-block_10-cs

            Stream stream = null;
            // >> radpdfviewer-showing-a-file-block_11-cs
            PdfDocumentSource source = new PdfDocumentSource(stream, PdfImportSettings.ReadOnDemand);
            // << radpdfviewer-showing-a-file-block_11-cs
        }


    }
}