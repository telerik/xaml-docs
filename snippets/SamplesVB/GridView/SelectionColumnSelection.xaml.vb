Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.GridView

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class SelectionColumnSelection
        Inherits Window
        Private radGridView As RadGridView

        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-selection-column-selection-example_1_setting_radgridview_s_canuserselectcolumns_property-vb
            radGridView.CanUserSelectColumns = True
            ' << radgridview-selection-column-selection-example_1_setting_radgridview_s_canuserselectcolumns_property-vb

            ' >> radgridview-selection-column-selection-example_3_setting_radgridview_s_columnsselectionbuttonvisibility_property_in_code-vb
            radGridView.ColumnsSelectionButtonVisibility = Visibility.Collapsed
            ' << radgridview-selection-column-selection-example_3_setting_radgridview_s_columnsselectionbuttonvisibility_property_in_code-vb

            ' >> radgridview-selection-column-selection-example_4_setting_a_column_s_isselected_property-vb
            radGridView.Columns("Name").IsSelected = True
            ' << radgridview-selection-column-selection-example_4_setting_a_column_s_isselected_property-vb

            ' >> radgridview-selection-column-selection-example_5_selecting_a_column_with_the_selectcellregion_method-vb
            radGridView.SelectCellRegion(New CellRegion(radGridView.Columns("Name").DisplayIndex, 0, 1, radGridView.Items.Count))
            ' << radgridview-selection-column-selection-example_5_selecting_a_column_with_the_selectcellregion_method-vb
        End Sub
    End Class
End Namespace
