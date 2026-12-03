using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections;
using Telerik.Windows.Controls.VirtualGrid;

namespace WpfApplication.SamplesCS.Virtualgrid
{
    public partial class FeaturesTooltip : Window
    {
        public FeaturesTooltip()
        {
            this.InitializeComponent();
        }

        // >> radvirtualgrid-features-tooltip-block_2-cs
        public class MyDataProvider : DataProvider
        {
            public MyDataProvider(IEnumerable source)
                : base(source) { }
            protected override void OnCellToolTipNeeded(VirtualGridCellToolTipEventArgs valueEventArgs)
            {
                base.OnCellToolTipNeeded(valueEventArgs);
                int columnIndex = valueEventArgs.ColumnIndex;
                int rowIndex = valueEventArgs.RowIndex;
                if (columnIndex > -1 && rowIndex == -1)
                {
                    valueEventArgs.Value = this.ItemProperties[columnIndex].Name + " Column:" + columnIndex;
                }
                else if (columnIndex > -1 && rowIndex > -1)
                {
                    valueEventArgs.Value = valueEventArgs.Value + " Row:" + rowIndex + "/Col:" + columnIndex;
                }
            }
        }
        // << radvirtualgrid-features-tooltip-block_2-cs

        // >> radvirtualgrid-features-tooltip-block_4-cs
        private void virtualGrid_CellValueNeeded(object sender, Telerik.Windows.Controls.VirtualGrid.CellValueEventArgs e)
        {
            e.Value = String.Format("{0}.{1}", e.RowIndex, e.ColumnIndex);
        }
        // << radvirtualgrid-features-tooltip-block_4-cs

        // >> radvirtualgrid-features-tooltip-block_5-cs
        private void virtualGrid_CellToolTipNeeded(object sender, Telerik.Windows.Controls.VirtualGridCellToolTipEventArgs e)
        {
            e.Value = String.Format("ToolTip Row:{0},Col:{1}", e.RowIndex, e.ColumnIndex);
        }
        // << radvirtualgrid-features-tooltip-block_5-cs

    }
}