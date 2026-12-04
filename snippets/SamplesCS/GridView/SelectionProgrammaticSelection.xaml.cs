using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System;
using Telerik.Windows.Controls.GridView;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class SelectionProgrammaticSelection : Window
    {
        private RadGridView radGridView;

        public class Employee
        {
        }

        public SelectionProgrammaticSelection()
        {
            this.InitializeComponent();

            var itemToSelect = new Object();
            var item = new Object();
            var itemToDeselect = new Object();
            var column = new GridViewDataColumn();
            var itemsToSelect = new List<object>();

            // >> radgridview-selection-programmatic-selection-example_1_accessing_radgridview_s_selected_item-cs
            Employee e = this.radGridView.SelectedItem as Employee;
            // << radgridview-selection-programmatic-selection-example_1_accessing_radgridview_s_selected_item-cs

            // >> radgridview-selection-programmatic-selection-example_2_setting_the_selecteditem_to_an_item_of_the_itemssource-cs
            this.radGridView.SelectedItem = ((ObservableCollection<Employee>)this.radGridView.ItemsSource).First();
            // << radgridview-selection-programmatic-selection-example_2_setting_the_selecteditem_to_an_item_of_the_itemssource-cs

            // >> radgridview-selection-programmatic-selection-example_3_setting_the_currentitem-cs
            this.radGridView.CurrentItem = ((ObservableCollection<Employee>)this.radGridView.ItemsSource).First();
            // << radgridview-selection-programmatic-selection-example_3_setting_the_currentitem-cs

            // >> radgridview-selection-programmatic-selection-example_4_adding_deselecting_an_item-cs
            this.radGridView.SelectedItems.Add(itemToSelect);
            this.radGridView.SelectedItems.Remove(itemToDeselect);
            // << radgridview-selection-programmatic-selection-example_4_adding_deselecting_an_item-cs

            // >> radgridview-selection-programmatic-selection-example_5_adding_removing_cells_from_selectedcells_collection-cs
            this.radGridView.SelectedCells.Add(new GridViewCellInfo(item, column, this.radGridView));
            this.radGridView.SelectedCells.Remove(new GridViewCellInfo(item, column, this.radGridView));
            // << radgridview-selection-programmatic-selection-example_5_adding_removing_cells_from_selectedcells_collection-cs

            // >> radgridview-selection-programmatic-selection-example_6_selecting_items-cs
            this.radGridView.Select(itemsToSelect);
            // << radgridview-selection-programmatic-selection-example_6_selecting_items-cs

            // >> radgridview-selection-programmatic-selection-example_7_selecting_all_items-cs
            this.radGridView.SelectAll();
            // << radgridview-selection-programmatic-selection-example_7_selecting_all_items-cs

            // >> radgridview-selection-programmatic-selection-example_8_deselecting_by_setting_selecteditem_to_null-cs
            this.radGridView.SelectedItem = null;
            // << radgridview-selection-programmatic-selection-example_8_deselecting_by_setting_selecteditem_to_null-cs

            // >> radgridview-selection-programmatic-selection-example_9_calling_selecteditem_s_clear_method-cs
            this.radGridView.SelectedItems.Clear();
            // << radgridview-selection-programmatic-selection-example_9_calling_selecteditem_s_clear_method-cs

            // >> radgridview-selection-programmatic-selection-example_10_selecting_single_cell_region-cs

            this.radGridView.SelectCellRegion(new CellRegion(0, 0, 2, 2));
            // << radgridview-selection-programmatic-selection-example_10_selecting_single_cell_region-cs

            // >> radgridview-selection-programmatic-selection-example_11_selecting_multiple_cell_regions-cs

            this.radGridView.SelectCellRegion(new List<CellRegion>()
           {
               new CellRegion(0, 0, 2, 2),
               new CellRegion(2, 3, 1, 1)
           });
            // << radgridview-selection-programmatic-selection-example_11_selecting_multiple_cell_regions-cs
        }
    }
}