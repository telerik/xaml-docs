using System.IO;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ExportHowToDisableExportColumn : Window
    {
        public ExportHowToDisableExportColumn()
        {
            this.InitializeComponent();
            Stream stream = null;
            var gridView = new RadGridView();

            // >> radgridview-export-how-to-disable-export-column-example_4_disabling_the_export_of_a_particular_column-cs
            var opt = new GridViewDocumentExportOptions()
            {
                ShowColumnHeaders = true,
            };
            opt.ExcludedColumns.Add(gridView.Columns[0]);

            gridView.ExportToPdf(stream, opt);
            // << radgridview-export-how-to-disable-export-column-example_4_disabling_the_export_of_a_particular_column-cs
        }


    }
}