using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.GridView.SpreadsheetStreamingExport;
using Microsoft.Win32;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ExportExcelExportWithSpreadsheetstreamingexport : Window
    {
        private RadGridView GridView;
        private OpenFileDialog dialog;

        public ExportExcelExportWithSpreadsheetstreamingexport()
        {
            this.InitializeComponent();

            // >> radgridview-export-excel-export-with-spreadsheetstreamingexport-example_1_exporting_radgridview_with_gridviewspreadstreamexport-cs
            GridViewSpreadStreamExport spreadStreamExport = new GridViewSpreadStreamExport(this.GridView);
            spreadStreamExport.SheetName = "Sheet1";
            spreadStreamExport.ExportFormat = SpreadStreamExportFormat.Xlsx;
            // << radgridview-export-excel-export-with-spreadsheetstreamingexport-example_1_exporting_radgridview_with_gridviewspreadstreamexport-cs
        }

        public void DummyMethod1()
        {
            // >> radgridview-export-excel-export-with-spreadsheetstreamingexport-example_1_exporting_radgridview_with_gridviewspreadstreamexport-cs
            GridViewSpreadStreamExport spreadStreamExport = new GridViewSpreadStreamExport(this.GridView);
            spreadStreamExport.RunExport(dialog.FileName.ToString(), new SpreadStreamExportRenderer());
            // << radgridview-export-excel-export-with-spreadsheetstreamingexport-example_1_exporting_radgridview_with_gridviewspreadstreamexport-cs
        }

        public void DummyMethod2()
        {
            // >> radgridview-export-excel-export-with-spreadsheetstreamingexport-example_2_exporting_radgridview_asynchronously-cs
            GridViewSpreadStreamExport spreadStreamExport = new GridViewSpreadStreamExport(this.GridView);
            spreadStreamExport.RunExportAsync(dialog.FileName.ToString(), new SpreadStreamExportRenderer());
            // << radgridview-export-excel-export-with-spreadsheetstreamingexport-example_2_exporting_radgridview_asynchronously-cs
        }

        public void DummyMethod3()
        {
            // >> radgridview-export-excel-export-with-spreadsheetstreamingexport-example_3_export_radgridview_with_headers_footers_and_default_styles-cs
            GridViewSpreadStreamExport spreadStreamExport = new GridViewSpreadStreamExport(this.GridView);
            spreadStreamExport.RunExport(
                dialog.FileName.ToString(),
                new SpreadStreamExportRenderer(),
                new GridViewSpreadStreamExportOptions()
                {
                    ShowColumnHeaders = true,
                    ShowColumnFooters = true,
                    ExportDefaultStyles = true

                });
            // << radgridview-export-excel-export-with-spreadsheetstreamingexport-example_3_export_radgridview_with_headers_footers_and_default_styles-cs
        }
    }
}