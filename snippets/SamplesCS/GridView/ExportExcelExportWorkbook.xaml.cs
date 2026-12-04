using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Documents.Spreadsheet.Model;
using Telerik.Documents.Spreadsheet.PropertySystem;
using Telerik.Documents.Common.Model;
using Telerik.Documents.Spreadsheet.Utilities;
using Microsoft.Win32;
using System.Windows.Media;
using Telerik.Documents.Spreadsheet.FormatProviders.OpenXml.Xlsx;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ExportExcelExportWorkbook : Window
    {
        private RadGridView clubsGrid;

        public ExportExcelExportWorkbook()
        {
            this.InitializeComponent();

            Workbook workbook = this.clubsGrid.ExportToWorkbook();

            // >> radgridview-export-excel-export-workbook-example_2_double_the_width_of_the_exported_columns-cs
            for (int i = 0; i < workbook.ActiveWorksheet.UsedCellRange.ColumnCount; i++)
            {
                workbook.ActiveWorksheet.Columns[i].SetWidth(new ColumnWidth(this.clubsGrid.Columns[i].ActualWidth * 2, true));
            }
            // << radgridview-export-excel-export-workbook-example_2_double_the_width_of_the_exported_columns-cs
        }

        // >> radgridview-export-excel-export-workbook-example_1_export_radgridview_to_a_workbook_and_modify_cell_style-cs
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //Instantiate the Workbook object
            Workbook workbook = this.clubsGrid.ExportToWorkbook();

            //Modify the created Workbook
            CellStyle wbStyle = workbook.Styles["Normal"];
            wbStyle.ForeColor = new ThemableColor(Colors.Green);
            wbStyle.FontFamily = new ThemableFontFamily(ThemeFontType.Major);
            wbStyle.FontSize = UnitHelper.PointToDip(16);
            wbStyle.VerticalAlignment = RadVerticalAlignment.Top;

            //Export the Workbook to an Excel file
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.DefaultExt = "xlsx";
            dialog.Filter = string.Format(@"{1} files (\*.{0})|\*.{0}|All files (\*.\*)|\*.\*", "xlsx", "Excel");
            dialog.FilterIndex = 1;

            if (dialog.ShowDialog() == true)
            {
                var provider = new XlsxFormatProvider();
                using (var output = dialog.OpenFile())
                {
                    provider.Export(workbook, output, null);
                }
            }
        }
        // << radgridview-export-excel-export-workbook-example_1_export_radgridview_to_a_workbook_and_modify_cell_style-cs       
    }
}