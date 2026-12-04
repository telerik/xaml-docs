using Microsoft.Identity.Client;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.GridView;

namespace WpfApplication.SamplesCS.GridView
{
    public class GridViewExpandableRow : GridViewRow
    {
    }

    public partial class HowToCustomizeUiProgrammatically : Window
    {
        private RadGridView RadGridView1;

        public HowToCustomizeUiProgrammatically()
        {
            this.InitializeComponent();

            // >> radgridview-how-to-customize-ui-programmatically-block_10-cs

            var rows = RadGridView1.ChildrenOfType<GridViewRow>().Where(r => r.ChildrenOfType<GridViewCell>().Where(c => c.Content.ToString() == "ALFKI" || c.Content.ToString() == "AROUT").Any()).ToList();
            rows.ForEach(r => r.Background = Brushes.Red);
            // << radgridview-how-to-customize-ui-programmatically-block_10-cs

            // >> radgridview-how-to-customize-ui-programmatically-block_11-cs
            var expandableRow = RadGridView1.ChildrenOfType<GridViewExpandableRow>().First();
            expandableRow.IsExpanded = true;
            // << radgridview-how-to-customize-ui-programmatically-block_11-cs

            // >> radgridview-how-to-customize-ui-programmatically-block_12-cs

            var groupHeader = RadGridView1.ChildrenOfType<GridViewGroupRow>().First();
            groupHeader.ChildrenOfType<System.Windows.Controls.Expander>().First().IsExpanded = false;
            // << radgridview-how-to-customize-ui-programmatically-block_12-cs

            // >> radgridview-how-to-customize-ui-programmatically-block_13-cs

            var unitPriceCells = RadGridView1.ChildrenOfType<GridViewCell>().Where(c => c.Column.UniqueName == "UnitPrice").ToList();
            unitPriceCells.ForEach(c => c.Background = Brushes.Orange);
            // << radgridview-how-to-customize-ui-programmatically-block_13-cs

            // >> radgridview-how-to-customize-ui-programmatically-block_14-cs
            var headerRow = RadGridView1.ChildrenOfType<GridViewHeaderRow>().First();
            headerRow.Height = 100;
            // << radgridview-how-to-customize-ui-programmatically-block_14-cs

            // >> radgridview-how-to-customize-ui-programmatically-block_15-cs

            var cells = RadGridView1.ChildrenOfType<GridViewCell>().Where(c => c.Column.UniqueName == "Test").ToList();
            cells.ForEach(c => c.ChildrenOfType<CheckBox>().First().IsChecked = true);
            // << radgridview-how-to-customize-ui-programmatically-block_15-cs
        }

        public void DummyMethod1()
        {
            // >> radgridview-how-to-customize-ui-programmatically-block_1-cs
            var rows = RadGridView1.ChildrenOfType<GridViewRow>();
            // << radgridview-how-to-customize-ui-programmatically-block_1-cs

            // >> radgridview-how-to-customize-ui-programmatically-block_2-cs
            var cells = RadGridView1.ChildrenOfType<GridViewCell>();
            // << radgridview-how-to-customize-ui-programmatically-block_2-cs

            // >> radgridview-how-to-customize-ui-programmatically-block_3-cs
            var headerCells = RadGridView1.ChildrenOfType<GridViewHeaderCell>();
            // << radgridview-how-to-customize-ui-programmatically-block_3-cs

            // >> radgridview-how-to-customize-ui-programmatically-block_4-cs
            var newRow = RadGridView1.ChildrenOfType<GridViewNewRow>().First();
            newRow.Visibility = Visibility.Visible;
            // << radgridview-how-to-customize-ui-programmatically-block_4-cs

            // >> radgridview-how-to-customize-ui-programmatically-block_5-cs
            var verticalScrollBar = RadGridView1.ChildrenOfType<System.Windows.Controls.Primitives.ScrollBar>().Where(s => s.Orientation == Orientation.Vertical).First();
            verticalScrollBar.Value = verticalScrollBar.Maximum;
            // << radgridview-how-to-customize-ui-programmatically-block_5-cs

            // >> radgridview-how-to-customize-ui-programmatically-block_6-cs

            var row = RadGridView1.ChildrenOfType<GridViewRow>().Where(r => r.ChildrenOfType<GridViewCell>().Where(c => c.Content.ToString() == "ALFKI").Any()).First();
            row.IsSelected = true;
            // << radgridview-how-to-customize-ui-programmatically-block_6-cs

            // >> radgridview-how-to-customize-ui-programmatically-block_7-cs

            var cell = RadGridView1.ChildrenOfType<GridViewCell>().Where(c => c.Content.ToString() == "ALFKI").First();
            cell.Content = "Changed!";
            // << radgridview-how-to-customize-ui-programmatically-block_7-cs            
        }

        public void DummyMethod2()
        {
            // >> radgridview-how-to-customize-ui-programmatically-block_8-cs
            var cell = RadGridView1.ChildrenOfType<GridViewCell>().Where(c => c.Content.ToString() == "ALFKI").First();
            cell.IsInEditMode = true;
            // << radgridview-how-to-customize-ui-programmatically-block_8-cs
        }

        // >> radgridview-how-to-customize-ui-programmatically-block_9-cs

        void Window1_Loaded(object sender, RoutedEventArgs e)
        {
            var verticalScrollBar = RadGridView1.ChildrenOfType<System.Windows.Controls.Primitives.ScrollBar>().Where(s => s.Orientation == Orientation.Vertical).First();
            verticalScrollBar.SizeChanged += new SizeChangedEventHandler(verticalScrollBar_SizeChanged);
            verticalScrollBar.Scroll += new ScrollEventHandler(verticalScrollBar_Scroll);
        }

        void verticalScrollBar_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            var visibleRowsCount = RadGridView1.ChildrenOfType<GridViewRow>().Where(r => r.Visibility == Visibility.Visible).Count();
        }

        void verticalScrollBar_Scroll(object sender, ScrollEventArgs e)
        {
            var visibleRowsCount = RadGridView1.ChildrenOfType<GridViewRow>().Where(r => r.Visibility == Visibility.Visible).Count();
        }
        // << radgridview-how-to-customize-ui-programmatically-block_9-cs

       
    }
}