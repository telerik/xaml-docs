using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Data;
using System.Collections;
using System;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ColumnsColumntypesColumnTypesComboboxColumn : Window
    {
        public class RadGridViewSampleData
        {
            public static IEnumerable GetCountries()
            {
                throw new NotImplementedException();
            }
        }

        public ColumnsColumntypesColumnTypesComboboxColumn()
        {
            this.InitializeComponent();

            var column = new GridViewComboBoxColumn();

            // >> radgridview-columns-columntypes-column-types-combobox-column-set_the_datamemberbinding_property_in_code-cs
            column.DataMemberBinding = new Binding("CountryId");
            column.UniqueName = "Country";
            // << radgridview-columns-columntypes-column-types-combobox-column-set_the_datamemberbinding_property_in_code-cs

            // >> radgridview-columns-columntypes-column-types-combobox-column-setting_the_itemssource_property_in_code-cs
            ((GridViewComboBoxColumn)this.radGridView.Columns["Country"]).ItemsSource = RadGridViewSampleData.GetCountries();
            // << radgridview-columns-columntypes-column-types-combobox-column-setting_the_itemssource_property_in_code-cs

            // >> radgridview-columns-columntypes-column-types-combobox-column-configure_displaymemberpath_and_selectedvaluepath_properties_in_code-cs
            column.SelectedValueMemberPath = "Id";
            column.DisplayMemberPath = "Name";
            // << radgridview-columns-columntypes-column-types-combobox-column-configure_displaymemberpath_and_selectedvaluepath_properties_in_code-cs
        }
    }
}