using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class EventsEdit : Window
    {
        public EventsEdit()
        {
            this.InitializeComponent();

            // >> radgridview-events-edit-block_2-cs
            this.radGridView.BeginningEdit += radGridView_BeginningEdit;
            // << radgridview-events-edit-block_2-cs

            // >> radgridview-events-edit-block_8-cs
            this.radGridView.CellEditEnded += radGridView_CellEditEnded;
            // << radgridview-events-edit-block_8-cs

            // >> radgridview-events-edit-block_11-cs
            this.radGridView.RowEditEnded += radGridView_RowEditEnded;
            // << radgridview-events-edit-block_11-cs
        }

        // >> radgridview-events-edit-block_3-cs
        private void radGridView_CancelBeginningEdit(object sender, Telerik.Windows.Controls.GridViewBeginningEditRoutedEventArgs e)
        {
            e.Cancel = true;
        }
        // << radgridview-events-edit-block_3-cs

        // >> radgridview-events-edit-block_4-cs
        private void radGridView_BeginningEdit(object sender, Telerik.Windows.Controls.GridViewBeginningEditRoutedEventArgs e)
        {
            if (e.Cell.Column.UniqueName == "CustomerID")
            {
                ToolTipService.SetToolTip(e.Cell, "Editing the ID may result in inconsistency in the database");
            }
        }
        // << radgridview-events-edit-block_4-cs

        // >> radgridview-events-edit-block_5-cs
        private void clubsGrid_PreparingCellForEdit(object sender, GridViewPreparingCellForEditEventArgs e)
        {
            if ((string)e.Column.Header == "Name")
            {
                var tb = e.EditingElement as TextBox;
                tb.TextWrapping = TextWrapping.Wrap;
            }
        }
        // << radgridview-events-edit-block_5-cs

        // >> radgridview-events-edit-block_6-cs
        private void clubsGrid_PreparedCellForEdit(object sender, GridViewPreparingCellForEditEventArgs e)
        {
            if ((string)e.Column.Header == "Name")
            {
                var tb = e.EditingElement as TextBox;
                //remove the selection of the text
                tb.SelectionLength = 0;
            }
        }
        // << radgridview-events-edit-block_6-cs

        public class Employee
        {
        }
     

        // >> radgridview-events-edit-block_9-cs
        private void radGridView_CellEditEnded(object sender, Telerik.Windows.Controls.GridViewCellEditEndedEventArgs e)
        {
            Employee editedEmployee = e.Cell.DataContext as Employee;
            string propertyName = e.Cell.Column.UniqueName;
            MessageBox.Show(string.Format("Property {0} is edited and newValue is {1}", propertyName, e.NewData));
        }
        // << radgridview-events-edit-block_9-cs

        private TextBlock textBlock1;

        // >> radgridview-events-edit-block_12-cs
        private void radGridView_RowEditEnded(object sender, Telerik.Windows.Controls.GridViewRowEditEndedEventArgs e)
        {
            Employee newEmployee = e.NewData as Employee;
            if (newEmployee != null)
            {
                textBlock1.Text = "e.NewData contains: " + newEmployee.ToString();
            }
        }
        // << radgridview-events-edit-block_12-cs
    }
}