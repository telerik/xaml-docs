using Telerik.Windows.Controls;
using System.Windows;
using System.IO;
using Telerik.Windows.Documents.FormatProviders.Html;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class ImportExportHtmlHtmlformatprovider : Window
    {
        public ImportExportHtmlHtmlformatprovider()
        {
            this.InitializeComponent();
        }

        private RadDocument CreateRadDocument()
        {
            return new RadDocument();
        }

        private void ImportFromStream()
        {
            // >> radrichtextbox-import-export-html-htmlformatprovider-block_1-cs
            using (Stream input = File.OpenRead(@"Sample.html"))
            {
                HtmlFormatProvider provider = new HtmlFormatProvider();
                RadDocument document = provider.Import(input);
            }
            // << radrichtextbox-import-export-html-htmlformatprovider-block_1-cs
        }

        private void ImportFromString()
        {
            // >> radrichtextbox-import-export-html-htmlformatprovider-block_2-cs
            string html = "<p>hello world!</p>";
            HtmlFormatProvider provider = new HtmlFormatProvider();
            RadDocument document = provider.Import(html);
            // << radrichtextbox-import-export-html-htmlformatprovider-block_2-cs
        }

        private void ExportToStream()
        {
            // >> radrichtextbox-import-export-html-htmlformatprovider-block_3-cs
            HtmlFormatProvider provider = new HtmlFormatProvider();
            using (Stream output = File.Create("Sample.html"))
            {
                RadDocument document = CreateRadDocument();
                provider.Export(document, output);
            }
            // << radrichtextbox-import-export-html-htmlformatprovider-block_3-cs
        }

        private void ExportToString()
        {
            // >> radrichtextbox-import-export-html-htmlformatprovider-block_4-cs
            RadDocument document = CreateRadDocument();
            HtmlFormatProvider provider = new HtmlFormatProvider();
            string html = provider.Export(document);
            // << radrichtextbox-import-export-html-htmlformatprovider-block_4-cs
        }

    }
}