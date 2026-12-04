using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ColumnsColumntypesColumnTypesBasicColumn : Window
    {
        public ColumnsColumntypesColumnTypesBasicColumn()
        {
            this.InitializeComponent();
            // >> radgridview-columns-columntypes-column-types-basic-column-example_2_define_gridviewcolumn_in_code-cs
            GridViewColumn column = new GridViewColumn();
            column.Header = "My Column";
            column.CellTemplate = this.radGridView.Resources["gridViewColumCellTemplate"] as DataTemplate;
            this.radGridView.Columns.Add(column);
            // << radgridview-columns-columntypes-column-types-basic-column-example_2_define_gridviewcolumn_in_code-cs
        }
    }
}