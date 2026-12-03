using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.GridView;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ExportHowToStyleExportedExcelmlDocuments : Window
    {
        public ExportHowToStyleExportedExcelmlDocuments()
        {
            this.InitializeComponent();
        }

        // >> radgridview-export-how-to-style-exported-excelml-documents-example_1_set_the_style_of_the_exported_element-cs
        private void clubsGrid_ElementExporting(object sender, GridViewElementExportingEventArgs e)
        {
            if (e.Element == ExportElement.Cell)
            {
                var column = e.Context as GridViewDataColumn;
                if (column.Header.ToString() == "Name")
                {
                    (e.VisualParameters as GridViewExcelMLVisualExportParameters).StyleId = "someStyle";
                }
            }
        }
        // << radgridview-export-how-to-style-exported-excelml-documents-example_1_set_the_style_of_the_exported_element-cs

        // >> radgridview-export-how-to-style-exported-excelml-documents-example_2_define_a_style-cs
        private void clubsGrid_InitializingExcelMLStyles(object sender, ExcelMLStylesEventArgs e)
        {
            ExcelMLStyle style = new ExcelMLStyle("someStyle");
            style.Alignment.Horizontal = ExcelMLHorizontalAlignment.Automatic;
            style.Font.Size = 15;
            style.Font.Italic = true;
            e.Styles.Add(style);
        }
        // << radgridview-export-how-to-style-exported-excelml-documents-example_2_define_a_style-cs
    }
}