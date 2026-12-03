using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.GridView;
using System.Data;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ManagingDataAddNewEntries : Window
    {
        public class Employee
        {
            public string FirstName { get; set; } 
            public string LastName { get; set; } 
        }

        public ManagingDataAddNewEntries()
        {
            this.InitializeComponent();

            // >> radgridview-managing-data-add-new-entries-adding_new_rows_with_begininsert-cs
            this.radGridView.BeginInsert();
            // << radgridview-managing-data-add-new-entries-adding_new_rows_with_begininsert-cs
        }

        // >> radgridview-managing-data-add-new-entries-the_addingnewdataitem_event_handler-cs
        private void radGridView_AddingNewDataItem(object sender, GridViewAddingNewEventArgs e)
        {
            var employee = new Employee();
            employee.FirstName = "John";
            employee.LastName = "Doe";
            e.NewObject = employee;
        }
        // << radgridview-managing-data-add-new-entries-the_addingnewdataitem_event_handler-cs

        private DataTable dataSource;

        // >> radgridview-managing-data-add-new-entries-adding_a_new_item_to_a_datatable-cs
        private void radGridView_AddingNewDataItem2(object sender, GridViewAddingNewEventArgs e)
        {
            e.Cancel = true;
            var newRow = this.dataSource.DefaultView.AddNew();
            newRow["FirstName"] = "John";
            newRow["LastName"] = "Doe";
            e.NewObject = newRow;
        }
        // << radgridview-managing-data-add-new-entries-adding_a_new_item_to_a_datatable-cs

        // >> radgridview-managing-data-add-new-entries-handling_the_roweditended_event-cs
        private void radGridView_RowEditEnded(object sender, GridViewRowEditEndedEventArgs e)
        {
            if (e.EditAction == GridViewEditAction.Cancel)
            {
                return;
            }
            if (e.EditOperationType == GridViewEditOperationType.Insert)
            {
                //Add the new entry to the data base.
            }
        }
        // << radgridview-managing-data-add-new-entries-handling_the_roweditended_event-cs
    }
}