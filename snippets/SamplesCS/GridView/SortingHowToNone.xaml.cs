using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class SortingHowToNone : Window
    {
        public SortingHowToNone()
        {
            this.InitializeComponent();
        }

        // >> radgridview-sorting-how-to-none-block_1-cs
        private void clubsGrid_Sorting(object sender, GridViewSortingEventArgs e)
        {
            if (e.NewSortingState == SortingState.None)
            {
                e.NewSortingState = SortingState.Ascending;
            }
        }
        // << radgridview-sorting-how-to-none-block_1-cs
    }
}