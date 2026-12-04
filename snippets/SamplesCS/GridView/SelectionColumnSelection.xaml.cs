using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.GridView;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class SelectionColumnSelection : Window
    {
        private RadGridView radGridView;

        public SelectionColumnSelection()
        {
            this.InitializeComponent();

            // >> radgridview-selection-column-selection-example_1_setting_radgridview_s_canuserselectcolumns_property-cs
            this.radGridView.CanUserSelectColumns = true;
            // << radgridview-selection-column-selection-example_1_setting_radgridview_s_canuserselectcolumns_property-cs

            // >> radgridview-selection-column-selection-example_3_setting_radgridview_s_columnsselectionbuttonvisibility_property_in_code-cs
            this.radGridView.ColumnsSelectionButtonVisibility = Visibility.Collapsed;
            // << radgridview-selection-column-selection-example_3_setting_radgridview_s_columnsselectionbuttonvisibility_property_in_code-cs

            // >> radgridview-selection-column-selection-example_4_setting_a_column_s_isselected_property-cs
            this.radGridView.Columns["Name"].IsSelected = true;
            // << radgridview-selection-column-selection-example_4_setting_a_column_s_isselected_property-cs

            // >> radgridview-selection-column-selection-example_5_selecting_a_column_with_the_selectcellregion_method-cs
            this.radGridView.SelectCellRegion(new CellRegion(this.radGridView.Columns["Name"].DisplayIndex, 0, 1, this.radGridView.Items.Count));
            // << radgridview-selection-column-selection-example_5_selecting_a_column_with_the_selectcellregion_method-cs
        }
    }
}