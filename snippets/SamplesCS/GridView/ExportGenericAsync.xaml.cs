using Microsoft.Win32;
using System.IO;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ExportGenericAsync : Window
    {
        private RadGridView clubsGrid = new RadGridView();

        public ExportGenericAsync()
        {
            this.InitializeComponent();

            // >> radgridview-export-generic-async-example_1_save_radgridview_s_conteint_in_a_excel_file-cs
            string extension = "xls";
            SaveFileDialog dialog = new SaveFileDialog()
            {
                DefaultExt = extension,
                Filter = string.Format(@"{1} files (*.{0})|*.{0}|All files (*.*)|*.*", extension, "Excel"),
                FilterIndex = 1
            };
            if (dialog.ShowDialog() == true)
            {
                Stream stream = dialog.OpenFile();
                clubsGrid.ExportAsync(stream,
                    new GridViewExportOptions()
                    {
                        Format = ExportFormat.ExcelML,
                        ShowColumnHeaders = true,
                        ShowColumnFooters = true,
                        ShowGroupFooters = false,
                    }, true);
            }
        }
        // << radgridview-export-generic-async-example_1_save_radgridview_s_conteint_in_a_excel_file-cs
    }
}