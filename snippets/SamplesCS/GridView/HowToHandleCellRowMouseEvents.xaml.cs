using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.GridView;
using System.Windows.Input;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class HowToHandleCellRowMouseEvents : Window
    {
        public HowToHandleCellRowMouseEvents()
        {
            this.InitializeComponent();
        }

        // >> radgridview-how-to-handle-cell-row-mouse-events-example_1_handling_cellloaded-cs
        private void RadGridView_CellLoaded(object sender, CellEventArgs e)
        {
            if (e.Cell is GridViewHeaderCell)
            {
                e.Cell.AddHandler(GridViewHeaderCell.MouseLeftButtonDownEvent, new MouseButtonEventHandler(OnHeaderCellMouseLeftButtonDown), true);
            }
            else if (e.Cell is GridViewCell)
            {
                e.Cell.AddHandler(GridViewCell.MouseLeftButtonDownEvent, new MouseButtonEventHandler(OnCellMouseLeftButtonDown), true);
            }
        }

        private void OnHeaderCellMouseLeftButtonDown(object sender, MouseButtonEventArgs mouseButtonEventArgs)
        {
            MessageBox.Show("Left-clicked header cell!");
        }

        private void OnCellMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            MessageBox.Show("Left-clicked cell!");
        }
        // << radgridview-how-to-handle-cell-row-mouse-events-example_1_handling_cellloaded-cs

        // >> radgridview-how-to-handle-cell-row-mouse-events-example_2_handling_cellunloaded-cs
        private void RadGridView_CellUnloaded(object sender, CellEventArgs e)
        {
            e.Cell.RemoveHandler(GridViewHeaderCell.MouseLeftButtonDownEvent, new MouseButtonEventHandler(OnHeaderCellMouseLeftButtonDown));
            e.Cell.RemoveHandler(GridViewHeaderCell.MouseLeftButtonDownEvent, new MouseButtonEventHandler(OnCellMouseLeftButtonDown));
        }
        // << radgridview-how-to-handle-cell-row-mouse-events-example_2_handling_cellunloaded-cs

        // >> radgridview-how-to-handle-cell-row-mouse-events-example_3_handling_rowloaded_rowunloaded-cs
        private void RadGridView_RowLoaded(object sender, RowLoadedEventArgs e)
        {
            if (e.Row is GridViewRow && !(e.Row is GridViewNewRow))
            {
                e.Row.AddHandler(GridViewRow.MouseRightButtonDownEvent, new MouseButtonEventHandler(OnMouseRightButtonDown), true);
            }
        }

        private void OnMouseRightButtonDown(object sender, MouseButtonEventArgs mouseButtonEventArgs)
        {
            var row = sender as GridViewRow;
            var club = row.DataContext as Club;
            MessageBox.Show($"Right-clicked {club.Name}!");
        }
        // << radgridview-how-to-handle-cell-row-mouse-events-example_3_handling_rowloaded_rowunloaded-cs

        // >> radgridview-how-to-handle-cell-row-mouse-events-example_4_handling_cellunloaded-cs
        private void RadGridView_RowUnloaded(object sender, RowUnloadedEventArgs e)
        {
            e.Row.RemoveHandler(GridViewRow.MouseRightButtonDownEvent, new MouseButtonEventHandler(OnMouseRightButtonDown));
        }
        // << radgridview-how-to-handle-cell-row-mouse-events-example_4_handling_cellunloaded-cs
    }
}