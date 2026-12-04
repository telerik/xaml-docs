using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.GridView;
using System.Windows.Data;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class HierarchicalGridviewHowToAccessChildGridview : Window
    {
        public HierarchicalGridviewHowToAccessChildGridview()
        {
            this.InitializeComponent();
        }

        // >> radgridview-hierarchical-gridview-how-to-access-child-gridview-block_2-cs
        private void employeeRadGridView_DataLoading(object sender, GridViewDataLoadingEventArgs e)
        {
            GridViewDataControl dataControl = (GridViewDataControl)sender;
            if (dataControl.ParentRow != null)
            {
                //dataControl is the child gridview
                dataControl.ShowGroupPanel = false;
                GridViewDataColumn column = new GridViewDataColumn();
                column.DataMemberBinding = new Binding("EmployeeID");
                dataControl.Columns.Add(column);
                column = new GridViewDataColumn();
                column.DataMemberBinding = new Binding("FirstName");
                dataControl.Columns.Add(column);
                column = new GridViewDataColumn();
                column.DataMemberBinding = new Binding("LastName");
                dataControl.Columns.Add(column);
                column = new GridViewDataColumn();
                column.DataMemberBinding = new Binding("Title");
                dataControl.Columns.Add(column);
            }
        }
        // << radgridview-hierarchical-gridview-how-to-access-child-gridview-block_2-cs
    }
}