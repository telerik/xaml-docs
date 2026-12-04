using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Virtualgrid
{
    public partial class FeaturesPinnedRowsAndColumns : Window
    {
        private RadVirtualGrid virtualGrid = new RadVirtualGrid();

        public FeaturesPinnedRowsAndColumns()
        {
            this.InitializeComponent();
        }

        private void Block1()
        {
            // >> radvirtualgrid-features-pinned-rows-and-columns-block_1-cs
            virtualGrid.PinRowTop(1);
            // << radvirtualgrid-features-pinned-rows-and-columns-block_1-cs
        }

        private void Block2()
        {
            // >> radvirtualgrid-features-pinned-rows-and-columns-block_2-cs
            virtualGrid.PinRowBottom(1);
            // << radvirtualgrid-features-pinned-rows-and-columns-block_2-cs
        }

        private void Block3()
        {
            // >> radvirtualgrid-features-pinned-rows-and-columns-block_3-cs
            virtualGrid.PinColumnLeft(1);
            // << radvirtualgrid-features-pinned-rows-and-columns-block_3-cs
        }

        private void Block4()
        {
            // >> radvirtualgrid-features-pinned-rows-and-columns-block_4-cs
            virtualGrid.PinColumnRight(1);
            // << radvirtualgrid-features-pinned-rows-and-columns-block_4-cs
        }

        private void Block5()
        {
            // >> radvirtualgrid-features-pinned-rows-and-columns-block_5-cs
            virtualGrid.UnpinRow(1);
            virtualGrid.UnpinColumn(1);
            // << radvirtualgrid-features-pinned-rows-and-columns-block_5-cs
        }

    }
}