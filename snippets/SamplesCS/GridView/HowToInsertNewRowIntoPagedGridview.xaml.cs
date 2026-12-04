using Telerik.Windows.Controls;
using System.Windows;
using System;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class HowToInsertNewRowIntoPagedGridview : Window
    {
        public HowToInsertNewRowIntoPagedGridview()
        {
            this.InitializeComponent();
        }

        // >> radgridview-how-to-insert-new-row-into-paged-gridview-block_1-cs
        private void clubsGrid_AddingNewDataItem(object sender, Telerik.Windows.Controls.GridView.GridViewAddingNewEventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                ((RadGridView)sender).Items.MoveToLastPage();
            }));
        }
        // << radgridview-how-to-insert-new-row-into-paged-gridview-block_1-cs
    }
}