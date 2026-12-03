using Telerik.Windows.Controls;
using System.Windows;
using System.IO;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class ImportExportDocxDocxformatprovider : Window
    {
        public ImportExportDocxDocxformatprovider()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox radRichTextBox = new RadRichTextBox();

        private RadDocument CreateRadDocument()
        {
            return new RadDocument();
        }

        private void ImportFromStream()
        {
            // >> radrichtextbox-import-export-docx-docxformatprovider-block_1-cs
            Telerik.Windows.Documents.FormatProviders.OpenXml.Docx.DocxFormatProvider provider = new Telerik.Windows.Documents.FormatProviders.OpenXml.Docx.DocxFormatProvider();
            using (FileStream inputStream = new FileStream("Sample.docx", FileMode.Open))
            {

                this.radRichTextBox.Document = provider.Import(inputStream);
            }
            // << radrichtextbox-import-export-docx-docxformatprovider-block_1-cs
        }

        private void ImportFromBytes(byte[] input)
        {
            // >> radrichtextbox-import-export-docx-docxformatprovider-block_2-cs
            Telerik.Windows.Documents.FormatProviders.OpenXml.Docx.DocxFormatProvider provider = new Telerik.Windows.Documents.FormatProviders.OpenXml.Docx.DocxFormatProvider();
            RadDocument document = provider.Import(input);
            // << radrichtextbox-import-export-docx-docxformatprovider-block_2-cs
        }

        private void ExportToStream()
        {
            // >> radrichtextbox-import-export-docx-docxformatprovider-block_3-cs
            Telerik.Windows.Documents.FormatProviders.OpenXml.Docx.DocxFormatProvider provider = new Telerik.Windows.Documents.FormatProviders.OpenXml.Docx.DocxFormatProvider();
            using (FileStream output = new FileStream("Sample.docx", FileMode.OpenOrCreate))
            {
                RadDocument document = this.radRichTextBox.Document;
                provider.Export(document, output);
            }
            // << radrichtextbox-import-export-docx-docxformatprovider-block_3-cs
        }

        private void ExportToBytes()
        {
            // >> radrichtextbox-import-export-docx-docxformatprovider-block_4-cs
            Telerik.Windows.Documents.FormatProviders.OpenXml.Docx.DocxFormatProvider provider = new Telerik.Windows.Documents.FormatProviders.OpenXml.Docx.DocxFormatProvider();
            RadDocument document = CreateRadDocument();
            byte[] output = provider.Export(document);
            // << radrichtextbox-import-export-docx-docxformatprovider-block_4-cs
        }
    }
}