using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ExportHowToColumnOfCell : Window
    {
        private RadGridView gridViewExport = new RadGridView();

        public ExportHowToColumnOfCell()
        {
            this.InitializeComponent();

            var cellStyle = new Telerik.Windows.Controls.GridView.CellSelectionStyle();

            // >> radgridview-export-how-to-column-of-cell-example_3_getting_the_column_of_the_corresponding_cell-cs
            this.gridViewExport.ElementExportingToDocument += (s, e) =>
            {
                if (e.Element == ExportElement.Cell)
                {
                    var cellExportingArgs = e as GridViewCellExportingEventArgs;
                    if (cellExportingArgs.Column == this.gridViewExport.Columns[2])
                    {
                        (cellExportingArgs.VisualParameters as GridViewDocumentVisualExportParameters).Style = cellStyle;
                    }
                }
            };
            // << radgridview-export-how-to-column-of-cell-example_3_getting_the_column_of_the_corresponding_cell-cs
        }

    }
}