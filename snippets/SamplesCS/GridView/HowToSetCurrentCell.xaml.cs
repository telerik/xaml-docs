using Telerik.Windows.Controls;
using System.Windows;
using System;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class HowToSetCurrentCell : Window
    {
        private RadGridView gridView;
        public HowToSetCurrentCell()
        {
            this.InitializeComponent();
        }

        // >> radgridview-how-to-set-current-cell-example_1_setting_the_current_cell_via_an_item_and_a_column-cs
        private void gridView_Loaded(object sender, EventArgs e)
        {
            gridView.CurrentCellInfo = new GridViewCellInfo(gridView.Items[5], gridView.Columns["Number"]);
            gridView.Focus();
        }
        // << radgridview-how-to-set-current-cell-example_1_setting_the_current_cell_via_an_item_and_a_column-cs
    }
}