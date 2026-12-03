using Telerik.Windows.Controls;
using System.Windows;
using System.IO;
using Microsoft.Win32;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ExportGenericExport : Window
    {
        private RadGridView gridView;

        public ExportGenericExport()
        {
            this.InitializeComponent();

            // >> radgridview-export-generic-export-example_2_save_content_to_string-cs
            string htmlExport = this.gridView.ToHtml(true);
            // << radgridview-export-generic-export-example_2_save_content_to_string-cs
        }

        // >> radgridview-export-generic-export-example_1_save_radgridview_s_content_in_excel_file-cs
        void btnExport_Click(object sender, RoutedEventArgs e)
        {
            string extension = "xls";
            SaveFileDialog dialog = new SaveFileDialog()
            {
                DefaultExt = extension,
                Filter = string.Format(@"{1} files (\*.{0})|\*.{0}|All files (*.*)|*.*", extension, "Excel"),
                FilterIndex = 1
            };
            if (dialog.ShowDialog() == true)
            {
                using (Stream stream = dialog.OpenFile())
                {
                    this.gridView.Export(stream,
                         new GridViewExportOptions()
                         {
                             Format = ExportFormat.Html,
                             ShowColumnHeaders = true,
                             ShowColumnFooters = true,
                             ShowGroupFooters = false,
                         });
                }
            }
        }
        // << radgridview-export-generic-export-example_1_save_radgridview_s_content_in_excel_file-cs
    }
}