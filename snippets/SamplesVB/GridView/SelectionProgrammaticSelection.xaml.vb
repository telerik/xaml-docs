Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.Linq
Imports System
Imports Telerik.Windows.Controls.GridView

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class SelectionProgrammaticSelection
        Inherits Window
        Private radGridView As RadGridView

        Public Class Employee
        End Class

        Public Sub New()
            Me.InitializeComponent()

            Dim itemToSelect = New [Object]()
            Dim item = New [Object]()
            Dim itemToDeselect = New [Object]()
            Dim column = New GridViewDataColumn()
            Dim itemsToSelect = New List(Of Object)()

            ' >> radgridview-selection-programmatic-selection-example_1_accessing_radgridview_s_selected_item-vb
            Dim e As Employee = TryCast(radGridView.SelectedItem, Employee)
            ' << radgridview-selection-programmatic-selection-example_1_accessing_radgridview_s_selected_item-vb

            ' >> radgridview-selection-programmatic-selection-example_2_setting_the_selecteditem_to_an_item_of_the_itemssource-vb
            radGridView.SelectedItem = CType(radGridView.ItemsSource, ObservableCollection(Of Employee)).First()
            ' << radgridview-selection-programmatic-selection-example_2_setting_the_selecteditem_to_an_item_of_the_itemssource-vb

            ' >> radgridview-selection-programmatic-selection-example_3_setting_the_currentitem-vb
            radGridView.CurrentItem = CType(radGridView.ItemsSource, ObservableCollection(Of Employee)).First()
            ' << radgridview-selection-programmatic-selection-example_3_setting_the_currentitem-vb

            ' >> radgridview-selection-programmatic-selection-example_4_adding_deselecting_an_item-vb
            radGridView.SelectedItems.Add(itemToSelect)
            radGridView.SelectedItems.Remove(itemToDeselect)
            ' << radgridview-selection-programmatic-selection-example_4_adding_deselecting_an_item-vb

            ' >> radgridview-selection-programmatic-selection-example_5_adding_removing_cells_from_selectedcells_collection-vb
            radGridView.SelectedCells.Add(New GridViewCellInfo(item, column, radGridView))
            radGridView.SelectedCells.Remove(New GridViewCellInfo(item, column, radGridView))
            ' << radgridview-selection-programmatic-selection-example_5_adding_removing_cells_from_selectedcells_collection-vb

            ' >> radgridview-selection-programmatic-selection-example_6_selecting_items-vb
            radGridView.Select(itemsToSelect)
            ' << radgridview-selection-programmatic-selection-example_6_selecting_items-vb

            ' >> radgridview-selection-programmatic-selection-example_7_selecting_all_items-vb
            radGridView.SelectAll()
            ' << radgridview-selection-programmatic-selection-example_7_selecting_all_items-vb

            ' >> radgridview-selection-programmatic-selection-example_8_deselecting_by_setting_selecteditem_to_null-vb
            radGridView.SelectedItem = Nothing
            ' << radgridview-selection-programmatic-selection-example_8_deselecting_by_setting_selecteditem_to_null-vb

            ' >> radgridview-selection-programmatic-selection-example_9_calling_selecteditem_s_clear_method-vb
            radGridView.SelectedItems.Clear()
            ' << radgridview-selection-programmatic-selection-example_9_calling_selecteditem_s_clear_method-vb

            ' >> radgridview-selection-programmatic-selection-example_10_selecting_single_cell_region-vb

            radGridView.SelectCellRegion(New CellRegion(0, 0, 2, 2))
            ' << radgridview-selection-programmatic-selection-example_10_selecting_single_cell_region-vb

            ' >> radgridview-selection-programmatic-selection-example_11_selecting_multiple_cell_regions-vb

            radGridView.SelectCellRegion(New List(Of CellRegion)() From {
    New CellRegion(0, 0, 2, 2),
    New CellRegion(2, 3, 1, 1)
})
            ' << radgridview-selection-programmatic-selection-example_11_selecting_multiple_cell_regions-vb
        End Sub
    End Class
End Namespace
