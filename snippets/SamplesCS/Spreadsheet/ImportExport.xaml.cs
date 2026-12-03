using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Documents.Spreadsheet.FormatProviders.OpenXml.Xlsx;
using System.IO;

namespace WpfApplication.SamplesCS.Spreadsheet
{
    public partial class ImportExport : Window
    {
        public ImportExport()
        {
            this.InitializeComponent();
        }

        private void Block5Method()
        {
            // >> radspreadsheet-import-export-block_5-cs

            this.radSpreadsheet.FormatProviders.Add(new Telerik.Documents.Spreadsheet.FormatProviders.TextBased.Txt.TxtFormatProvider());
            this.radSpreadsheet.FormatProviders.Add(new Telerik.Documents.Spreadsheet.FormatProviders.TextBased.Csv.CsvFormatProvider());
            this.radSpreadsheet.FormatProviders.Add(new Telerik.Documents.Spreadsheet.FormatProviders.Pdf.PdfFormatProvider());
            this.radSpreadsheet.FormatProviders.Add(new Telerik.Documents.Spreadsheet.FormatProviders.OpenXml.Xlsx.XlsxFormatProvider());
            // << radspreadsheet-import-export-block_5-cs
        }

        private void Block6Method(string fileName)
        {
            // >> radspreadsheet-import-export-block_6-cs

            XlsxFormatProvider formatProvider = new XlsxFormatProvider();

            using (Stream input = new FileStream(fileName, FileMode.Open))
            {
                this.radSpreadsheet.Workbook = formatProvider.Import(input, null);
            }
            // << radspreadsheet-import-export-block_6-cs
        }

        private void Block7Method(string fileName)
        {
            // >> radspreadsheet-import-export-block_7-cs

            XlsxFormatProvider formatProvider = new XlsxFormatProvider();

            using (Stream output = new FileStream(fileName, FileMode.Create))
            {
                formatProvider.Export(this.radSpreadsheet.Workbook, output, null);
            }
            // << radspreadsheet-import-export-block_7-cs
        }
    }
}