using Telerik.Windows.Controls;
using System.Windows;
using System;
using Telerik.Windows.Controls.GridView;
using Telerik.Documents.Spreadsheet.Model;
using Telerik.Windows.Controls.GridView.SpreadsheetStreamingExport;
using Telerik.Documents.SpreadsheetStreaming;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ExportHowToExportDatetime : Window
    {
        private RadGridView radGridView;

        public ExportHowToExportDatetime()
        {
            this.InitializeComponent();

            // >> radgridview-export-how-to-export-datetime-exporting_datetime_values_to_excel-cs
            this.radGridView.ElementExportingToDocument += (s, e) =>
            {
                if (e.Element == ExportElement.Cell)
                {
                    var cellExportingArgs = e as GridViewCellExportingEventArgs;
                    if ((cellExportingArgs.Column as GridViewDataColumn) == this.radGridView.Columns[1])
                    {
                        var parameters = cellExportingArgs.VisualParameters as GridViewDocumentVisualExportParameters;
                        parameters.Style = new CellSelectionStyle()
                        {
                            Format = new CellValueFormat("m/d/yyyy")
                        };
                    }
                }
            };
            // << radgridview-export-how-to-export-datetime-exporting_datetime_values_to_excel-cs

        }

        // >> radgridview-export-how-to-export-datetime-specify_a_format_when_exporting_with_the_gridviewspreadstreamexport_class-cs
        private static void SpreadStreamExport_ElementExportingToDocument(object sender, GridViewSpreadStreamElementExportingEventArgs e)
        {
            if (e.Element == SpreadStreamExportElement.Cell && e.Value is DateTime)
            {
                e.Style = new SpreadStreamCellStyle()
                {
                    CellFormat = new SpreadCellFormat()
                    {
                        NumberFormat = BuiltInNumberFormats.GetDayMonthLongYear() + " " + BuiltInNumberFormats.GetHourMinuteSecondAMPM()
                    }
                };
            }
        }
        // << radgridview-export-how-to-export-datetime-specify_a_format_when_exporting_with_the_gridviewspreadstreamexport_class-cs
    }
}