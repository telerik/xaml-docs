using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.FormatProviders;
using Telerik.Windows.Documents.FormatProviders.Html;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class ImportExportFeaturesDataProviders : Window
    {
        public ImportExportFeaturesDataProviders()
        {
            this.InitializeComponent();
        }

        // >> radrichtextbox-import-export-features-data-providers-block_4-cs
        private void XamlDataProvider_SetupDocument(object sender, Telerik.Windows.Documents.FormatProviders.SetupDocumentEventArgs e)
        {
            e.Document.LayoutMode = Telerik.Windows.Documents.Model.DocumentLayoutMode.Paged;
        }
        // << radrichtextbox-import-export-features-data-providers-block_4-cs

        private void RegisterHtmlProvider()
        {
            // >> radrichtextbox-import-export-features-data-providers-block_8-cs
            DocumentFormatProvidersManager.RegisterFormatProvider(new HtmlFormatProvider());
            // << radrichtextbox-import-export-features-data-providers-block_8-cs
        }

    }
}