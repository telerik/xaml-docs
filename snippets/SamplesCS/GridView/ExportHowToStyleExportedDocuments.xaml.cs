using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Documents.Common.Model;
using Telerik.Documents.Spreadsheet.Model;
using Telerik.Windows.Controls.GridView;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ExportHowToStyleExportedDocuments : Window
    {
        public ExportHowToStyleExportedDocuments()
        {
            this.InitializeComponent();
        }

        // >> radgridview-export-how-to-style-exported-documents-example_1_style_exported_xlsx_pdf_document-cs
        private void ElementExportingToDocument(object sender, GridViewElementExportingToDocumentEventArgs e)
        {
            if (e.Element == ExportElement.HeaderRow)
            {
                (e.VisualParameters as GridViewDocumentVisualExportParameters).Style = new CellSelectionStyle()
                {
                    FontSize = 20,
                    IsBold = true,
                    Fill = new PatternFill(PatternType.Solid, Colors.Blue, Colors.Blue),
                    ForeColor = new ThemableColor(Colors.White)
                };
            }
            else if (e.Element == ExportElement.Row)
            {
                (e.VisualParameters as GridViewDocumentVisualExportParameters).Style = new CellSelectionStyle()
                {
                    Fill = new PatternFill(PatternType.Solid, Colors.White, Colors.White),
                    ForeColor = new ThemableColor(Colors.Black)
                };
            }
        }
        // << radgridview-export-how-to-style-exported-documents-example_1_style_exported_xlsx_pdf_document-cs
    }
}