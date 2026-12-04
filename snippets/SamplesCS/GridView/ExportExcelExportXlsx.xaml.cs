using Microsoft.Win32;
using System.IO;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ExportExcelExportXlsx : Window
    {
        private RadGridView gridViewExport;

        public ExportExcelExportXlsx()
        {
            this.InitializeComponent();
            Stream stream = null;
            // >> radgridview-export-excel-export-xlsx-example_2_configuring_exportdefaultstyles_setting-cs
            gridViewExport.ExportToXlsx(stream,
                new GridViewDocumentExportOptions()
                {
                    ShowColumnHeaders = true,
                    ShowColumnFooters = true,
                    ShowGroupFooters = true,
                    ExportDefaultStyles = true

                });
            // << radgridview-export-excel-export-xlsx-example_2_configuring_exportdefaultstyles_setting-cs

        }

        // >> radgridview-export-excel-export-xlsx-example_1_use_of_exporttoxlsx_method-cs
        private void btnExport_Click(object sender, RoutedEventArgs e)
        {
            string extension = "xlsx";

            Microsoft.Win32.SaveFileDialog dialog = new Microsoft.Win32.SaveFileDialog()
            {
                DefaultExt = extension,
                Filter = string.Format(@"{1} files (*.{0})|*.{0}|All files (*.*)|*.*", extension, "Excel"),
                FilterIndex = 1
            };

            if (dialog.ShowDialog() == true)
            {
                using (System.IO.Stream stream = dialog.OpenFile())
                {
                    gridViewExport.ExportToXlsx(stream,
                        new GridViewDocumentExportOptions()
                        {
                            ShowColumnFooters = true,
                            ShowColumnHeaders = true,
                            ShowGroupFooters = true
                        });
                }
            }
        }
        // << radgridview-export-excel-export-xlsx-example_1_use_of_exporttoxlsx_method-cs

        public void DummyMethod1()
        {
            var dialog = new OpenFileDialog();

            // >> radgridview-export-excel-export-xlsx-example_3_setting_the_autofitcolumnswidth_property_to_false-cs
            if (dialog.ShowDialog() == true)
            {
                using (Stream stream = dialog.OpenFile())
                {
                    gridViewExport.ExportToXlsx(stream,
                        new GridViewDocumentExportOptions()
                        {
                            ShowColumnHeaders = true,
                            ShowColumnFooters = true,
                            ShowGroupFooters = true,
                            ExportDefaultStyles = true,
                            AutoFitColumnsWidth = false
                        });
                }
            }
            // << radgridview-export-excel-export-xlsx-example_3_setting_the_autofitcolumnswidth_property_to_false-cs

            // >> radgridview-export-excel-export-xlsx-example_4_setting_showgroupheaderrowaggregates-cs
            if (dialog.ShowDialog() == true)
            {
                using (Stream stream = dialog.OpenFile())
                {
                    gridViewExport.ExportToXlsx(stream,
                        new GridViewDocumentExportOptions()
                        {
                            ShowColumnFooters = true,
                            ShowColumnHeaders = true,
                            ShowGroupFooters = true,
                            ShowGroupHeaderRowAggregates = false
                        });
                }
            }
            // << radgridview-export-excel-export-xlsx-example_4_setting_showgroupheaderrowaggregates-cs
        }
    }
}