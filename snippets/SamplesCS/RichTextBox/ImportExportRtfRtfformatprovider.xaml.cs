using Telerik.Windows.Controls;
using System.Windows;
using System.IO;
using Telerik.Windows.Documents.FormatProviders.Rtf;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class ImportExportRtfRtfformatprovider : Window
    {
        public ImportExportRtfRtfformatprovider()
        {
            this.InitializeComponent();
        }

        private RadDocument CreateRadDocument()
        {
            return new RadDocument();
        }

        private void ImportFromStream()
        {
            // >> radrichtextbox-import-export-rtf-rtfformatprovider-block_1-cs
            RtfFormatProvider provider = new RtfFormatProvider();
            using (Stream input = File.OpenRead("Sample.rtf"))
            {
                RadDocument document = provider.Import(input);
            }
            // << radrichtextbox-import-export-rtf-rtfformatprovider-block_1-cs
        }

        private void ImportFromString(string input)
        {
            // >> radrichtextbox-import-export-rtf-rtfformatprovider-block_2-cs
            RtfFormatProvider provider = new RtfFormatProvider();
            RadDocument document = provider.Import(input);
            // << radrichtextbox-import-export-rtf-rtfformatprovider-block_2-cs
        }

        private void ExportToStream()
        {
            // >> radrichtextbox-import-export-rtf-rtfformatprovider-block_3-cs
            RtfFormatProvider provider = new RtfFormatProvider();
            using (Stream output = File.Create("sample.rtf"))
            {
                RadDocument document = CreateRadDocument();
                provider.Export(document, output);
            }
            // << radrichtextbox-import-export-rtf-rtfformatprovider-block_3-cs
        }

        private void ExportToString()
        {
            // >> radrichtextbox-import-export-rtf-rtfformatprovider-block_4-cs
            RtfFormatProvider provider = new RtfFormatProvider();
            RadDocument document = CreateRadDocument();
            string output = provider.Export(document);
            // << radrichtextbox-import-export-rtf-rtfformatprovider-block_4-cs
        }

    }
}