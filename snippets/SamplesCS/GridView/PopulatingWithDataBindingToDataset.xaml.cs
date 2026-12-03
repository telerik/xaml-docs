using Telerik.Windows.Controls;
using System.Windows;
using System.Data;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class PopulatingWithDataBindingToDataset : Window
    {
        public PopulatingWithDataBindingToDataset()
        {
            this.InitializeComponent();
        }

        // >> radgridview-populating-with-data-binding-to-dataset-example_1_setting_up_the_viewmodel-cs
        public class MainViewModel : ViewModelBase
        {
            private DataSet dataSet;
            public DataSet DataSet
            {
                get
                {
                    if (this.dataSet == null)
                    {
                        this.dataSet = this.CreateDataSet();
                    }

                    return this.dataSet;
                }
            }

            private DataSet CreateDataSet()
            {
                DataSet dataSet = new DataSet();
                var parentTable = new DataTable("Managers");
                dataSet.Tables.Add(parentTable);

                parentTable.Columns.Add(new System.Data.DataColumn("Id", typeof(int)));
                parentTable.Columns.Add(new System.Data.DataColumn("FirstName", typeof(string)));
                parentTable.Columns.Add(new System.Data.DataColumn("LastName", typeof(string)));
                parentTable.Columns.Add(new System.Data.DataColumn("City", typeof(string)));
                parentTable.PrimaryKey = new DataColumn[] { parentTable.Columns["Id"] };

                for (int i = 1; i <= 50; i++)
                {
                    var row = parentTable.NewRow();
                    row["Id"] = i;
                    row["FirstName"] = "FirstName " + i;
                    row["LastName"] = "LastName" + i;
                    row["City"] = "City " + i;
                    parentTable.Rows.Add(row);
                }

                var childTable = new DataTable("Employees");
                dataSet.Tables.Add(childTable);

                childTable.Columns.Add(new System.Data.DataColumn("Id", typeof(int)));
                childTable.Columns.Add(new System.Data.DataColumn("ManagerId", typeof(int)));
                childTable.Columns.Add(new System.Data.DataColumn("FirstName", typeof(string)));
                childTable.Columns.Add(new System.Data.DataColumn("LastName", typeof(string)));
                childTable.Columns.Add(new System.Data.DataColumn("City", typeof(string)));
                childTable.PrimaryKey = new DataColumn[] { childTable.Columns["Id"] };

                DataColumn fkColumn = childTable.Columns["ManagerId"];
                DataColumn pkColumn = parentTable.Columns["Id"];

                // required to enable hierarchy
                parentTable.ChildRelations.Add(new DataRelation("ParentChildRelation", pkColumn, fkColumn));

                for (int i = 1; i <= 500; i++)
                {
                    var row = childTable.NewRow();
                    row["Id"] = i + 50;
                    row["ManagerId"] = (i % 50) + 1;
                    row["FirstName"] = "FirstName " + i;
                    row["LastName"] = "LastName" + i;
                    row["City"] = "City " + i;
                    childTable.Rows.Add(row);
                }

                return dataSet;
            }
        }
        // << radgridview-populating-with-data-binding-to-dataset-example_1_setting_up_the_viewmodel-cs
    }
}