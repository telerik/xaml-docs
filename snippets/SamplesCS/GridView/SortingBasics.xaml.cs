using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class SortingBasics : Window
    {
        public SortingBasics()
        {
            this.InitializeComponent();
        }

        // >> radgridview-sorting-basics-example_5_cancel_the_sorting_of_a_column-cs
        private void radGridView_Sorting(object sender, GridViewSortingEventArgs e)
        {
            e.Cancel = true;
        }
        // << radgridview-sorting-basics-example_5_cancel_the_sorting_of_a_column-cs

        // >> radgridview-sorting-basics-example_7_change_the_textalignment_of_the_sorted_column-cs
        private GridViewColumn previousColumn;
        private void radGridView_Sorted(object sender, GridViewSortedEventArgs e)
        {
            if (this.previousColumn != null)
            {
                this.previousColumn.TextAlignment = TextAlignment.Left;
            }

            e.Column.TextAlignment = TextAlignment.Right;
            this.previousColumn = e.Column;
        }
        // << radgridview-sorting-basics-example_7_change_the_textalignment_of_the_sorted_column-cs
    }
}