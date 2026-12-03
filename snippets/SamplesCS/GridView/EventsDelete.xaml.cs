using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class EventsDelete : Window
    {
        public EventsDelete()
        {
            this.InitializeComponent();
            // >> radgridview-events-delete-block_2-cs
            this.gridView.Deleting += gridView_Deleting;
            // << radgridview-events-delete-block_2-cs

            // >> radgridview-events-delete-block_5-cs
            this.gridView.Deleted += gridView_Deleted;
            // << radgridview-events-delete-block_5-cs
        }

        private void gridView_Deleted(object sender, GridViewDeletedEventArgs e)
        {
            throw new NotImplementedException();
        }

        // >> radgridview-events-delete-block_3-cs
        protected IEnumerable<Object> itemsToBeDeleted;

        private void gridView_Deleting(object sender, Telerik.Windows.Controls.GridViewDeletingEventArgs e)
        {
            //store the items to be deleted
            itemsToBeDeleted = e.Items;

            //cancel the event so the item is not deleted
            //and wait for the user confirmation
            e.Cancel = true;
            //open the Confirm dialog
            RadWindow.Confirm("Are you sure?", this.OnRadWindowClosed);
        }

        private void OnRadWindowClosed(object sender, WindowClosedEventArgs e)
        {
            //check whether the user confirmed
            bool shouldDelete = e.DialogResult.HasValue ? e.DialogResult.Value : false;
            if (shouldDelete)
            {
                foreach (var club in itemsToBeDeleted)
                {
                    gridView.Items.Remove(club);
                }
            }
        }
        // << radgridview-events-delete-block_3-cs

      
    }
}