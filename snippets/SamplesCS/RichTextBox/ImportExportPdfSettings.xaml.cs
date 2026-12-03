using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.FormatProviders.Pdf;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class ImportExportPdfSettings : Window
    {
        public ImportExportPdfSettings()
        {
            this.InitializeComponent();
        }

        private void ConfigurePdfExport()
        {
        // >> radrichtextbox-import-export-pdf-settings-block_1-cs
        PdfExportSettings pdfExportSettings = new PdfExportSettings();
        pdfExportSettings.ContentsDeflaterCompressionLevel = 9;
	pdfExportSettings.DrawPageBodyBackground = false;
	
	PdfFormatProvider pdfFormatProvider = new PdfFormatProvider();
        pdfFormatProvider.ExportSettings = pdfExportSettings;
// << radrichtextbox-import-export-pdf-settings-block_1-cs
        }

    }
}