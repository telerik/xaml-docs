using Telerik.Windows.Controls;
using System.Windows;
using System.IO;
using Microsoft.Win32;
using Telerik.Documents.Model;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ExportPdfExportPdf : Window
    {
        private RadGridView gridViewExport = new RadGridView();

        public ExportPdfExportPdf()
        {
            this.InitializeComponent();

            Stream stream = null;
            var dialog = new OpenFileDialog();

            // >> radgridview-export-pdf-export-pdf-example_2_configuring_exportdefaultstyles_property-cs
            gridViewExport.ExportToPdf(stream,

                   new GridViewPdfExportOptions()
                   {
                       ShowColumnHeaders = true,
                       ShowColumnFooters = true,
                       ShowGroupFooters = true,
                       ExportDefaultStyles = true

                   });
            // << radgridview-export-pdf-export-pdf-example_2_configuring_exportdefaultstyles_property-cs

            // >> radgridview-export-pdf-export-pdf-example_3_setting_the_autofitcolumnswidth_property_to_false-cs
            gridViewExport.ExportToPdf(stream,

                   new GridViewDocumentExportOptions()
                   {
                       ShowColumnHeaders = true,
                       ShowColumnFooters = true,
                       ShowGroupFooters = true,
                       ExportDefaultStyles = true,
                       AutoFitColumnsWidth = false

                   });
            // << radgridview-export-pdf-export-pdf-example_3_setting_the_autofitcolumnswidth_property_to_false-cs            
        }

        public void DummyMethod1()
        {
            var dialog = new OpenFileDialog();            

            // >> radgridview-export-pdf-export-pdf-example_4_setting_showgroupheaderrowaggregates-cs
            if (dialog.ShowDialog() == true)
            {
                using (Stream stream = dialog.OpenFile())
                {
                    gridViewExport.ExportToPdf(stream,
                        new GridViewDocumentExportOptions()
                        {
                            ShowColumnFooters = true,
                            ShowColumnHeaders = true,
                            ShowGroupFooters = true,
                            ShowGroupHeaderRowAggregates = false
                        });
                }
            }
            // << radgridview-export-pdf-export-pdf-example_4_setting_showgroupheaderrowaggregates-cs
        }

        // >> radgridview-export-pdf-export-pdf-example_1_usage_of_method_exporttopdf-cs
        private void btnExport_Click(object sender, RoutedEventArgs e)
        {
            string extension = "pdf";

            SaveFileDialog dialog = new SaveFileDialog()
            {
                DefaultExt = extension,
                Filter = string.Format(@"{1} files (*.{0})|*.{0}|All files (*.*)|*.*", extension, "Pdf"),
                FilterIndex = 1
            };

            if (dialog.ShowDialog() == true)
            {
                using (Stream stream = dialog.OpenFile())
                {
                    gridViewExport.ExportToPdf(stream,
                        new GridViewPdfExportOptions()
                        {
                            ShowColumnFooters = true,
                            ShowColumnHeaders = true,
                            ShowGroupFooters = true,
                            PageOrientation = PageOrientation.Landscape
                        });
                }
            }
        }
        // << radgridview-export-pdf-export-pdf-example_1_usage_of_method_exporttopdf-cs
    }
}