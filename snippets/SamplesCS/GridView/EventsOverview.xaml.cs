using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.GridView;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class EventsOverview : Window
    {
        public EventsOverview()
        {
            this.InitializeComponent();
        }

        // >> radgridview-events-overview-example_1_shows_if_the_row_is_expanded-cs
        private void ClubsGrid_RowIsExpandedChanged(object sender, Telerik.Windows.Controls.GridView.RowEventArgs e)
        {
            var row = e.Row as GridViewRow;
            MessageBox.Show(row.IsExpanded.ToString());
        }
        // << radgridview-events-overview-example_1_shows_if_the_row_is_expanded-cs

        // >> radgridview-events-overview-example_2_cancel_the_expanding-cs
        private void ClubsGrid_RowIsExpandedChanging(object sender, Telerik.Windows.Controls.GridView.RowCancelEventArgs e)
        {
            e.Cancel = true;
        }
        // << radgridview-events-overview-example_2_cancel_the_expanding-cs
    }
}