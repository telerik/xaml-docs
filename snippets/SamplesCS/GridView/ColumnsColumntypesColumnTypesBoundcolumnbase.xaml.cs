using Telerik.Windows.Controls;
using System.Windows;
using System.Linq;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ColumnsColumntypesColumnTypesBoundcolumnbase : Window
    {
        private RadGridView RadGridView1;
        public ColumnsColumntypesColumnTypesBoundcolumnbase()
        {
            this.InitializeComponent();

            // >> radgridview-columns-columntypes-column-types-boundcolumnbase-example_1_iterating_over_cells_in_all_visible_columns_and_accessing_their_values-cs
            var visibleColumns = RadGridView1.Columns.OfType<GridViewBoundColumnBase>()
                                 .Where(c => c.IsVisible)
                                 .OrderBy(c => c.DisplayIndex).ToList();
            for (var i = 0; i < RadGridView1.Items.Count; i++)
            {
                for (var j = 0; j < visibleColumns.Count; j++)
                {
                    var value = visibleColumns[j].GetValueForItem(RadGridView1.Items[i]);
                }
            }
            // << radgridview-columns-columntypes-column-types-boundcolumnbase-example_1_iterating_over_cells_in_all_visible_columns_and_accessing_their_values-cs
        }
    }

       
}