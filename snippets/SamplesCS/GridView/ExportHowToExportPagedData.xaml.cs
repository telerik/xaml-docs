using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ExportHowToExportPagedData : Window
    {
        public ExportHowToExportPagedData()
        {
            this.InitializeComponent();
        }

        // >> radgridview-export-how-to-export-paged-data-example_1_handling_the_elementexporting_event-cs
        private void clubsGrid_ElementExporting(object sender, GridViewElementExportingEventArgs e)
        {
            if (e.Element == ExportElement.Cell)
            {
                var column = e.Context as GridViewDataColumn;
                if (column.Header.ToString() == "My String Column")
                {
                    e.Value = string.Format(@"=T(""{0}"")", e.Value);
                }
            }
        }
        // << radgridview-export-how-to-export-paged-data-example_1_handling_the_elementexporting_event-cs
    }
}