using System;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ColumnsReorderingColumns : Window
    {
        public ColumnsReorderingColumns()
        {
            this.InitializeComponent();

            // >> radgridview-columns-reordering-columns-example_2_disable_reordering_in_code-cs
            this.radGridView.CanUserReorderColumns = false;
            // << radgridview-columns-reordering-columns-example_2_disable_reordering_in_code-cs

            // >> radgridview-columns-reordering-columns-example_4_disable_reordering_for_a_particular_column_in_code-cs
            this.radGridView.Columns[0].IsReorderable = false;
            // << radgridview-columns-reordering-columns-example_4_disable_reordering_for_a_particular_column_in_code-cs

            // >> radgridview-columns-reordering-columns-example_6_reorder_using_displayindex_in_code-cs
            this.radGridView.Columns[0].DisplayIndex = 0;
            this.radGridView.Columns[1].DisplayIndex = 2;
            this.radGridView.Columns[2].DisplayIndex = 1;
            // << radgridview-columns-reordering-columns-example_6_reorder_using_displayindex_in_code-cs

            // >> radgridview-columns-reordering-columns-example_8_using_the_scrollingsettingsbehavior_in_code-cs
            ScrollViewer.SetHorizontalScrollBarVisibility(this.radGridView, ScrollBarVisibility.Visible);
            ScrollingSettingsBehavior.SetIsEnabled(this.radGridView, true);
            ScrollingSettingsBehavior.SetScrollAreaPadding(this.radGridView, new Thickness(5, 20, 5, 20));
            ScrollingSettingsBehavior.SetScrollStep(this.radGridView, 1.5);
            ScrollingSettingsBehavior.SetScrollStepTime(this.radGridView, new TimeSpan(0, 0, 0, 5));
            // << radgridview-columns-reordering-columns-example_8_using_the_scrollingsettingsbehavior_in_code-cs
        }
    }
}