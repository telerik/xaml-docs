using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Data;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ColumnsColumntypesColumnTypesDataColumn : Window
    {
        public ColumnsColumntypesColumnTypesDataColumn()
        {
            this.InitializeComponent();

            // >> radgridview-columns-columntypes-column-types-data-column-example_2_define_gridviewdatacolumn_in_code-cs
            GridViewDataColumn column = new GridViewDataColumn();
            column.DataMemberBinding = new Binding("Id");
            this.radGridView.Columns.Add(column);
            // << radgridview-columns-columntypes-column-types-data-column-example_2_define_gridviewdatacolumn_in_code-cs
        }
    }
}