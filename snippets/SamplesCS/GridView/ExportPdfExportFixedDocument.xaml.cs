using Telerik.Windows.Controls;
using System.Windows;
using Microsoft.Win32;
using Telerik.Documents.Fixed.Model;
using Telerik.Documents.Fixed.FormatProviders.Pdf;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ExportPdfExportFixedDocument : Window
    {
        private RadGridView clubsGrid;

        public ExportPdfExportFixedDocument()
        {
            this.InitializeComponent();
        }

        // >> radgridview-export-pdf-export-fixed-document-example_1_export_radgridview_to_a_radfixeddocument_and_rotate_the_page_90_degrees-cs
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //Instantiate the RadFixedDocument object
            RadFixedDocument fixedDoc = this.clubsGrid.ExportToRadFixedDocument();

            //Modify the RadFixedDocument object
            foreach (var page in fixedDoc.Pages)
            {
                var actualPage = page as RadFixedPage;
                actualPage.Rotation = Telerik.Documents.Fixed.Model.Data.Rotation.Rotate90;
            }

            //Export the RadFixedDocument to a PDF file
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.DefaultExt = "*.pdf";

            if (dialog.ShowDialog() == true)
            {

                var provider = new PdfFormatProvider();
                using (var output = dialog.OpenFile())
                {
                    provider.Export(fixedDoc, output, null);
                }
            }
        }
        // << radgridview-export-pdf-export-fixed-document-example_1_export_radgridview_to_a_radfixeddocument_and_rotate_the_page_90_degrees-cs
    }
}