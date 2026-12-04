using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Data;
using System;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ExportHowToExportGroupHeaderCellContent : Window
    {
        public ExportHowToExportGroupHeaderCellContent()
        {
            this.InitializeComponent();
        }

        // >> radgridview-export-how-to-export-group-header-cell-content-example_1_custom_group_header_cell_export_content-cs
        private void Grid_ElementExportingToDocument(object sender, GridViewElementExportingToDocumentEventArgs e)
        {
            if (e.Element == ExportElement.GroupHeaderCell)
            {
                var group = e.DataContext as QueryableCollectionViewGroup;
                string value = group.Key.ToString() + " (" + group.ItemCount + " items)" + new String(' ', 4);
                foreach (var result in group.AggregateResults)
                {
                    value += result.Caption + " " + result.FormattedValue + new String(' ', 4);
                }

                e.Value = value;
            }
        }
        // << radgridview-export-how-to-export-group-header-cell-content-example_1_custom_group_header_cell_export_content-cs
    }
}