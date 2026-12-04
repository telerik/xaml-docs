using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Virtualgrid
{
    public partial class SelectionProgrammaticSelection : Window
    {
        private RadVirtualGrid VirtualGrid = new RadVirtualGrid();

        public SelectionProgrammaticSelection()
        {
            this.InitializeComponent();
        }

        private void Block1()
        {
            // >> radvirtualgrid-selection-programmatic-selection-block_1-cs
            this.VirtualGrid.SelectCellRegion
                       (new Telerik.Windows.Controls.VirtualGrid.CellRegion(1, 1, 2, 5));
            // << radvirtualgrid-selection-programmatic-selection-block_1-cs
        }

        private void Block2()
        {
            // >> radvirtualgrid-selection-programmatic-selection-block_2-cs
            this.VirtualGrid.SelectedIndex = 1;
            // << radvirtualgrid-selection-programmatic-selection-block_2-cs
        }

    }
}