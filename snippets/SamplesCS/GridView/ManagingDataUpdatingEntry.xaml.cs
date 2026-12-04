using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ManagingDataUpdatingEntry : Window
    {
        public ManagingDataUpdatingEntry()
        {
            this.InitializeComponent();
        }

        // >> radgridview-managing-data-updating-entry-block_1-cs
        this.radGridView.BeginEdit();
        // << radgridview-managing-data-updating-entry-block_1-cs

        // >> radgridview-managing-data-updating-entry-block_3-cs
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.radGridView.BeginEdit();
        }
        // << radgridview-managing-data-updating-entry-block_3-cs

        // >> radgridview-managing-data-updating-entry-block_5-cs
        private void radGridView_BeginningEdit(object sender, GridViewBeginningEditRoutedEventArgs e)
        {
        }
        // << radgridview-managing-data-updating-entry-block_5-cs

        // >> radgridview-managing-data-updating-entry-block_6-cs
        private void radGridView_RowEditEnded(object sender, GridViewRowEditEndedEventArgs e)
        {
            if (e.EditAction == GridViewEditAction.Cancel)
            {
                return;
            }
            if (e.EditOperationType == GridViewEditOperationType.Edit)
            {
                //Update the entry in the data base based on your logic.
            }
        }
        // << radgridview-managing-data-updating-entry-block_6-cs
    }
}