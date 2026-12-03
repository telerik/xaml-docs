using Telerik.Windows.Controls;
using System.Windows;
using System.IO;
using Telerik.Windows.Documents.FormatProviders.Txt;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class ImportExportPlainTextTxtTxtformatprovider : Window
    {
        public ImportExportPlainTextTxtTxtformatprovider()
        {
            this.InitializeComponent();
        }

        private RadDocument CreateRadDocument()
        {
            return new RadDocument();
        }

        private void ImportFromStream()
        {
            // >> radrichtextbox-import-export-plain-text-txt-txtformatprovider-block_1-cs
            TxtFormatProvider provider = new TxtFormatProvider();
            using (Stream input = File.OpenRead("Sample.txt"))
            {
                RadDocument document = provider.Import(input);
            }
            // << radrichtextbox-import-export-plain-text-txt-txtformatprovider-block_1-cs
        }

        private void ImportFromString(string input)
        {
            // >> radrichtextbox-import-export-plain-text-txt-txtformatprovider-block_2-cs
            TxtFormatProvider provider = new TxtFormatProvider();
            RadDocument document = provider.Import(input);
            // << radrichtextbox-import-export-plain-text-txt-txtformatprovider-block_2-cs
        }

        private void ExportToStream()
        {
            // >> radrichtextbox-import-export-plain-text-txt-txtformatprovider-block_3-cs
            TxtFormatProvider provider = new TxtFormatProvider();
            using (Stream output = File.OpenWrite("sample.txt"))
            {
                RadDocument document = CreateRadDocument();
                provider.Export(document, output);
            }
            // << radrichtextbox-import-export-plain-text-txt-txtformatprovider-block_3-cs
        }

        private void ExportToString()
        {
            // >> radrichtextbox-import-export-plain-text-txt-txtformatprovider-block_4-cs
            TxtFormatProvider provider = new TxtFormatProvider();
            RadDocument document = CreateRadDocument();
            string output = provider.Export(document);
            // << radrichtextbox-import-export-plain-text-txt-txtformatprovider-block_4-cs
        }

    }
}