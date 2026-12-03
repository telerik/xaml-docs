using Telerik.Windows.Controls;
using System.Windows;
using System.ComponentModel.DataAnnotations;
using Microsoft.Identity.Client;
using System.Windows.Data;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ColumnsDefiningColumns : Window
    {
        public ColumnsDefiningColumns()
        {
            this.InitializeComponent();

            // >> radgridview-columns-defining-columns-example_4_defining_a_gridviewdatacolumn_programmatically-cs
            GridViewDataColumn column = new GridViewDataColumn();
            // << radgridview-columns-defining-columns-example_4_defining_a_gridviewdatacolumn_programmatically-cs

        }

        // >> radgridview-columns-defining-columns-example_1_defining_the_business_object-cs
        public class Employee
        {
            [DisplayAttribute(AutoGenerateField = false)]
            public int EmployeeId
            {
                get;
                set;
            }
            [DisplayAttribute(Name = "First Name")]
            public string FirstName
            {
                get;
                set;
            }
            [DisplayAttribute(Name = "Last Name")]
            public string LastName
            {
                get;
                set;
            }
        }
        // << radgridview-columns-defining-columns-example_1_defining_the_business_object-cs

        // >> radgridview-columns-defining-columns-example_2_customizing_auto_generated_columns-cs

        private void gridView_AutoGeneratingColumn(object sender, GridViewAutoGeneratingColumnEventArgs e)
        {
            if ((e.Column as GridViewDataColumn).DataMemberBinding.Path.Path == "Name")
            {
                var newColumn = new GridViewDataColumn();
                newColumn.CopyPropertiesFrom(e.Column);
                newColumn.Header = "Full Name";
                newColumn.Width = 100;
                e.Column = newColumn;
            }
        }
        // << radgridview-columns-defining-columns-example_2_customizing_auto_generated_columns-cs

        private RadGridView clubsGrid;

        public void DummyMethod1()
        {
            // >> radgridview-columns-defining-columns-example_6_defining_a_column_programmatically_with_uniquename_property_set-cs
            GridViewDataColumn column = new GridViewDataColumn();
            column.DataMemberBinding = new Binding("FirstName");
            column.Header = "My Column";
            this.radGridView.AutoGenerateColumns = false;
            this.radGridView.Columns.Add(column);
            // << radgridview-columns-defining-columns-example_6_defining_a_column_programmatically_with_uniquename_property_set-cs

            // >> radgridview-columns-defining-columns-example_7_accessing_a_column_by_index-cs
            var myColumn = this.radGridView.Columns["MyColumn"];
            myColumn = this.radGridView.Columns[0];
            // << radgridview-columns-defining-columns-example_7_accessing_a_column_by_index-cs

            // >> radgridview-columns-defining-columns-example_8_copying_the_properties_of_one_column_to_another-cs
            GridViewDataColumn col = new GridViewDataColumn();
            col.CopyPropertiesFrom(this.clubsGrid.Columns[0]);
            this.clubsGrid.Columns.Add(col);
            // << radgridview-columns-defining-columns-example_8_copying_the_properties_of_one_column_to_another-cs
        }
    }
}