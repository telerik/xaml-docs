using System;
using System.Linq;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.GridView.GridView;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ColumnsFrozenColumns : Window
    {
        public ColumnsFrozenColumns()
        {
            this.InitializeComponent();

            // >> radgridview-columns-frozen-columns-setting_leftfrozencolumncount-cs
            this.radGridView.LeftFrozenColumnCount = 2;
            // << radgridview-columns-frozen-columns-setting_leftfrozencolumncount-cs

            // >> radgridview-columns-frozen-columns-setting_rightfrozencolumncount-cs
            this.radGridView.RightFrozenColumnCount = 2;
            // << radgridview-columns-frozen-columns-setting_rightfrozencolumncount-cs

            // >> radgridview-columns-frozen-columns-subscribing_to_the_frozencolumnschanged_event-cs
            gridView.FrozenColumnsChanged += new EventHandler<FrozenColumnsChangedEventArgs>(gridView_FrozenColumnsChanged);
            // << radgridview-columns-frozen-columns-subscribing_to_the_frozencolumnschanged_event-cs

            // >> radgridview-columns-frozen-columns-setting_the_leftfrozencolumnsplitterthreshold_and_rightfrozencolumnsplitterthreshold_properties-cs
            this.radGridView.LeftFrozenColumnSplitterThreshold = 0.3;
            this.radGridView.RightFrozenColumnSplitterThreshold = 0.7;
            // << radgridview-columns-frozen-columns-setting_the_leftfrozencolumnsplitterthreshold_and_rightfrozencolumnsplitterthreshold_properties-cs
        }

        // >> radgridview-columns-frozen-columns-using_the_frozencolumnschanged_event-cs
        private void gridView_FrozenColumnsChanged(object sender, Telerik.Windows.Controls.GridView.GridView.FrozenColumnsChangedEventArgs e)
        {
            var msg = "Added: " + string.Join(", ", e.AddedFrozenColumns.Select(x => x.UniqueName)) +
                "\nRemoved: " + string.Join(", ", e.RemovedFrozenColumns.Select(x => x.UniqueName)) +
                "\nAll: " + string.Join(", ", e.AllFrozenColumns.Select(x => x.UniqueName));
            MessageBox.Show(msg);
        }
        // << radgridview-columns-frozen-columns-using_the_frozencolumnschanged_event-cs

       
    }
}