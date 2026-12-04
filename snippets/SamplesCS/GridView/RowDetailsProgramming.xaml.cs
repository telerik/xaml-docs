using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls.GridView;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class RowDetailsProgramming : Window
    {
        public RowDetailsProgramming()
        {
            this.InitializeComponent();
        }

        // >> radgridview-row-details-programming-example_2_setting_the_background_of_the_detailselement-cs
        private void radGridView_LoadingRowDetails(object sender, GridViewRowDetailsEventArgs e)
        {
            StackPanel element = e.DetailsElement as StackPanel;
            if (e.Row.IsAlternating)
            {
                element.Background = new SolidColorBrush(Colors.Black);
            }
            else
            {
                element.Background = new SolidColorBrush(Colors.White);
            }
        }
        // << radgridview-row-details-programming-example_2_setting_the_background_of_the_detailselement-cs

        // >> radgridview-row-details-programming-example_3_accessing_the_expanded_item-cs
        private void clubsGrid_LoadingRowDetails(object sender,
                   Telerik.Windows.Controls.GridView.GridViewRowDetailsEventArgs e)
        {
            var club = e.Row.DataContext as Club;
        }
        // << radgridview-row-details-programming-example_3_accessing_the_expanded_item-cs
    }
}