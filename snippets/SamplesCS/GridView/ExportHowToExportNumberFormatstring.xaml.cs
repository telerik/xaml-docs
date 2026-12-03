using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Documents.Spreadsheet.Model;
using Telerik.Windows.Controls.GridView;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ExportHowToExportNumberFormatstring : Window
    {
        public ExportHowToExportNumberFormatstring()
        {
            this.InitializeComponent();
        }

        // >> radgridview-export-how-to-export-number-formatstring-example_1_handling_the_elementexportingtodocument_event-cs
        private void Grid_ElementExportingToDocument(object sender, GridViewElementExportingToDocumentEventArgs e)
        {
            if (e.Element == ExportElement.Cell)
            {
                var cellExportingArgs = e as GridViewCellExportingEventArgs;
                if (cellExportingArgs?.Value == null)
                    return;

                var tryDouble = double.TryParse(cellExportingArgs.Value.ToString(), out var d);
                if (tryDouble)
                {
                    var parameters = cellExportingArgs.VisualParameters as GridViewDocumentVisualExportParameters;
                    parameters.Style = new CellSelectionStyle()
                    {
                        Format = new CellValueFormat("0.00")
                    };
                    cellExportingArgs.Value = d;
                    return;
                }

                var tryInt = int.TryParse(cellExportingArgs.Value.ToString(), out var i);
                if (tryInt)
                {
                    var parameters = cellExportingArgs.VisualParameters as GridViewDocumentVisualExportParameters;
                    parameters.Style = new CellSelectionStyle()
                    {
                        Format = new CellValueFormat("0")
                    };
                    cellExportingArgs.Value = i;
                    return;
                }
            }
        }
        // << radgridview-export-how-to-export-number-formatstring-example_1_handling_the_elementexportingtodocument_event-cs

        // >> radgridview-export-how-to-export-number-formatstring-example_2_handling_the_elementexporting_event-cs
        private void Grid_ElementExporting(object sender, GridViewElementExportingEventArgs e)
        {
            if (e.Element == ExportElement.Cell)
            {
                var tryInt = int.TryParse(e.Value.ToString().Replace(",", ""), out var i);
                if (tryInt)
                {
                    e.Value = i;
                }

                var tryDouble = double.TryParse(e.Value.ToString().Replace(",", ""), out var d);
                if (tryDouble)
                {
                    e.Value = d;
                }
            }
        }
        // << radgridview-export-how-to-export-number-formatstring-example_2_handling_the_elementexporting_event-cs
    }
}