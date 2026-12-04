using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ManagingDataHowToFocusFirstCellInsert : Window
    {
        public ManagingDataHowToFocusFirstCellInsert()
        {
            this.InitializeComponent();
        }

        // >> radgridview-managing-data-how-to-focus-first-cell-insert-block_1-cs
        private void clubsGrid_AddingNewDataItem(object sender, Telerik.Windows.Controls.GridView.GridViewAddingNewEventArgs e)
        {
            var grid = e.OwnerGridViewItemsControl;
            grid.CurrentColumn = grid.Columns[0];
        }
        // << radgridview-managing-data-how-to-focus-first-cell-insert-block_1-cs
    }
}