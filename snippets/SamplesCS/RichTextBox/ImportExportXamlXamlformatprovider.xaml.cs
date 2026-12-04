using Telerik.Windows.Controls;
using System.Windows;
using System.IO;
using Telerik.Windows.Documents.FormatProviders.Xaml;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class ImportExportXamlXamlformatprovider : Window
    {
        public ImportExportXamlXamlformatprovider()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox radRichTextBox = new RadRichTextBox();

        private void ImportFromStream()
        {
            // >> radrichtextbox-import-export-xaml-xamlformatprovider-block_1-cs
            XamlFormatProvider xamlformatProvider = new XamlFormatProvider();
            using (FileStream inputStream = new FileStream("XamlDocument.xaml", FileMode.Open))
            {

                this.radRichTextBox.Document = xamlformatProvider.Import(inputStream);
            }
            // << radrichtextbox-import-export-xaml-xamlformatprovider-block_1-cs
        }

        private void ExportToStream()
        {
            // >> radrichtextbox-import-export-xaml-xamlformatprovider-block_2-cs
            XamlFormatProvider provider = new XamlFormatProvider();
            using (FileStream output = new FileStream("XamlDocument.xaml", FileMode.OpenOrCreate))
            {
                RadDocument document = this.radRichTextBox.Document;
                provider.Export(document, output);
            }
            // << radrichtextbox-import-export-xaml-xamlformatprovider-block_2-cs
        }
    }
}