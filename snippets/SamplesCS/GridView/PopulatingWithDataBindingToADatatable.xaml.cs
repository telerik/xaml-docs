using Telerik.Windows.Controls;
using System.Windows;
using System.Data;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class PopulatingWithDataBindingToADatatable : Window
    {
        public PopulatingWithDataBindingToADatatable()
        {
            this.InitializeComponent();
        }

        // >> radgridview-populating-with-data-binding-to-a-datatable-example_1_setting_up_the_viewmodel-cs
        public class MyViewModel : ViewModelBase
        {
            private DataTable datatable;
            public DataTable DataTable
            {
                get
                {
                    if (this.datatable == null)
                    {
                        this.datatable = this.CreateDataTable();
                    }

                    return this.datatable;
                }
            }

            private DataTable CreateDataTable()
            {
                var dataTable = new DataTable();

                dataTable.Columns.Add(new System.Data.DataColumn("FirstName", typeof(string)));
                dataTable.Columns.Add(new System.Data.DataColumn("LastName", typeof(string)));
                dataTable.Columns.Add(new System.Data.DataColumn("City", typeof(string)));

                for (int i = 1; i <= 50; i++)
                {
                    var row = dataTable.NewRow();
                    row["FirstName"] = "FirstName " + i;
                    row["LastName"] = "LastName" + i;
                    row["City"] = "City " + i;
                    dataTable.Rows.Add(row);
                }

                return dataTable;
            }
        }
        // << radgridview-populating-with-data-binding-to-a-datatable-example_1_setting_up_the_viewmodel-cs
    }
}