using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.FormatProviders;
using Telerik.Windows.Documents.FormatProviders.Html;
using Telerik.Windows.Documents.FormatProviders.OpenXml.Docx;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class ImportExportFeaturesImportExportFormatprovidersmanager : Window
    {
        public ImportExportFeaturesImportExportFormatprovidersmanager()
        {
            this.InitializeComponent();
        }

        private class CustomHtmlFormatProvider : HtmlFormatProvider
        {
        }

        private void RegisterCustomProvider()
        {
            // >> radrichtextbox-import-export-features-import-export-formatprovidersmanager-block_1-cs

            DocumentFormatProvidersManager.RegisterFormatProvider(new CustomHtmlFormatProvider());
            // << radrichtextbox-import-export-features-import-export-formatprovidersmanager-block_1-cs
        }

        private void ConfigureDocxProvider()
        {
            // >> radrichtextbox-import-export-features-import-export-formatprovidersmanager-block_3-cs

            DocxFormatProvider docxFormatProvider = DocumentFormatProvidersManager.GetProviderByExtension("docx") as DocxFormatProvider;
            docxFormatProvider.ExportSettings.FieldResultMode = FieldDisplayMode.Code;
            // << radrichtextbox-import-export-features-import-export-formatprovidersmanager-block_3-cs
        }

    }
}