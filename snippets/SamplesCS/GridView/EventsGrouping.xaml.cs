using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.GridView;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class EventsGrouping : Window
    {
        public EventsGrouping()
        {
            this.InitializeComponent();

            // >> radgridview-events-grouping-block_2-cs
            clubsGrid.Grouping += clubsGrid_Grouping;
            clubsGrid.Grouped += clubsGrid_Grouped;
            clubsGrid.GroupRowIsExpandedChanged += clubsGrid_GroupRowIsExpandedChanged;
            clubsGrid.GroupRowIsExpandedChanging += clubsGrid_GroupRowIsExpandedChanging;
            // << radgridview-events-grouping-block_2-cs
        }



        // >> radgridview-events-grouping-block_3-cs
        private void clubsGrid_Grouping(object sender, GridViewGroupingEventArgs e)
        {
            if (e.Action == GroupingEventAction.Place && e.Index > 0)
            {
                e.Cancel = true;
            }
        }
        // << radgridview-events-grouping-block_3-cs

        // >> radgridview-events-grouping-block_4-cs
        private void clubsGrid_Grouped(object sender, GridViewGroupedEventArgs e)
        {
            GridViewDataColumn column = ((Telerik.Windows.Controls.GridView.ColumnGroupDescriptor)(e.GroupDescriptor)).Column as GridViewDataColumn;
            MessageBox.Show("The GridView was grouped by column: " + column.Header.ToString());
        }
        // << radgridview-events-grouping-block_4-cs

        // >> radgridview-events-grouping-block_5-cs
        private void clubsGrid_GroupRowIsExpandedChanging(object sender, Telerik.Windows.Controls.GridView.GroupRowCancelEventArgs e)
        {
            e.Cancel = true;
        }
        // << radgridview-events-grouping-block_5-cs

        // >> radgridview-events-grouping-block_6-cs
        private void clubsGrid_GroupRowIsExpandedChanged(object sender, Telerik.Windows.Controls.GridView.GroupRowEventArgs e)
        {
            GridViewGroupRow expandedGroup = e.Row as GridViewGroupRow;
            if (expandedGroup.IsExpanded)
            {
                expandedGroup.Background = new SolidColorBrush(Colors.Red);
            }
            else
            {
                expandedGroup.Background = new SolidColorBrush(Colors.Green);
            }
        }
        // << radgridview-events-grouping-block_6-cs
    }
}