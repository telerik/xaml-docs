using System;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.GridView;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ColumnsHowToScrollItem : Window
    {
        private RadGridView radgridView;

        public ColumnsHowToScrollItem()
        {
            this.InitializeComponent();

            // >> radgridview-columns-how-to-scroll-item-example_1_scroll_to_the_last_row_and_last_column-cs
            this.radgridView.ScrollIntoViewAsync(this.radgridView.Items[this.radgridView.Items.Count - 1], //the row
                                              this.radgridView.Columns[this.radgridView.Columns.Count - 1], //the column
                                              new Action<FrameworkElement>((f) =>
                                              {
                                                  (f as GridViewRow).IsSelected = true; // the callback method; if it is not necessary, you may set that parameter to null;
                                              }));
            // << radgridview-columns-how-to-scroll-item-example_1_scroll_to_the_last_row_and_last_column-cs

            // >> radgridview-columns-how-to-scroll-item-example_2_scroll_into_the_last_row_and_last_column_of_radgridview-cs
            this.radgridView.ScrollIndexIntoViewAsync(this.radgridView.Items.Count - 1, //the row
                                              this.radgridView.Columns[this.radgridView.Columns.Count - 1], //the column
                                              new Action<FrameworkElement>((f) =>
                                              {
                                                  (f as GridViewRow).IsSelected = true; // the callback method; if it is not necessary, you may set that parameter to null;
                                              }), null);
            // << radgridview-columns-how-to-scroll-item-example_2_scroll_into_the_last_row_and_last_column_of_radgridview-cs
        }
    }
}