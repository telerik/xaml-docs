using Telerik.Windows.Controls;
using System.Windows;
using System.IO;
using Telerik.Windows.Documents.FormatProviders.Pdf;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class ImportExportPdfPdfformatprovider : Window
    {
        public ImportExportPdfPdfformatprovider()
        {
            this.InitializeComponent();
        }

        private RadDocument CreateRadDocument()
        {
            return new RadDocument();
        }

        private void ExportToStream()
        {
            // >> radrichtextbox-import-export-pdf-pdfformatprovider-block_1-cs
            PdfFormatProvider provider = new PdfFormatProvider();
            using (Stream output = File.OpenWrite("sample.pdf"))
            {
                RadDocument document = CreateRadDocument();
                provider.Export(document, output);
            }
            // << radrichtextbox-import-export-pdf-pdfformatprovider-block_1-cs
        }

    }
}