using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.GridView;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ManagingDataHowToGetDataFromRow : Window
    {
        private RadGridView clubsGrid;
        public ManagingDataHowToGetDataFromRow()
        {
            this.InitializeComponent();
        }

        // >> radgridview-managing-data-how-to-get-data-from-row-block_1-cs
        private void Button1_Click(object sender, RoutedEventArgs e)
        {
            Club club = this.clubsGrid.SelectedItem as Club;
            string message = string.Format("Name: {0} \n Established: {1} \n Capacity: {2}", club.Name,
                                 club.Established,
                                 club.StadiumCapacity);
            MessageBox.Show(message);
        }
        // << radgridview-managing-data-how-to-get-data-from-row-block_1-cs

        // >> radgridview-managing-data-how-to-get-data-from-row-block_2-cs
        void clubsGrid_RowActivated(object sender, Telerik.Windows.Controls.GridView.RowEventArgs e)
        {
            var row = e.Row as GridViewRow;
            Club club = row.Item as Club;
            string message = string.Format("Name: {0} \n Established: {1} \n Capacity: {2}", club.Name,
                                 club.Established,
                                 club.StadiumCapacity);
            MessageBox.Show(message);
        }
        // << radgridview-managing-data-how-to-get-data-from-row-block_2-cs
    }
}