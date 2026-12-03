Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Data
Imports System.Collections
Imports System

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ColumnsColumntypesColumnTypesComboboxColumn
        Inherits Window
        Public Class RadGridViewSampleData
            Public Shared Function GetCountries() As IEnumerable
                Throw New NotImplementedException()
            End Function
        End Class

        Public Sub New()
            Me.InitializeComponent()

            Dim column = New GridViewComboBoxColumn()

            ' >> radgridview-columns-columntypes-column-types-combobox-column-set_the_datamemberbinding_property_in_code-vb
            column.DataMemberBinding = New Binding("CountryId")
            column.UniqueName = "Country"
            ' << radgridview-columns-columntypes-column-types-combobox-column-set_the_datamemberbinding_property_in_code-vb

            ' >> radgridview-columns-columntypes-column-types-combobox-column-setting_the_itemssource_property_in_code-vb
            CType(Me.radGridView.Columns("Country"), GridViewComboBoxColumn).ItemsSource = RadGridViewSampleData.GetCountries()
            ' << radgridview-columns-columntypes-column-types-combobox-column-setting_the_itemssource_property_in_code-vb

            ' >> radgridview-columns-columntypes-column-types-combobox-column-configure_displaymemberpath_and_selectedvaluepath_properties_in_code-vb
            column.SelectedValueMemberPath = "Id"
            column.DisplayMemberPath = "Name"
            ' << radgridview-columns-columntypes-column-types-combobox-column-configure_displaymemberpath_and_selectedvaluepath_properties_in_code-vb
        End Sub
    End Class
End Namespace
