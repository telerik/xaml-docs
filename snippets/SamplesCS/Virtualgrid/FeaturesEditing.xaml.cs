using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Windows.Controls;
using Telerik.Windows.Controls.VirtualGrid;

namespace WpfApplication.SamplesCS.Virtualgrid
{
    public partial class FeaturesEditing : Window
    {
        private RadVirtualGrid VirtualGrid = new RadVirtualGrid();

        public FeaturesEditing()
        {
            this.InitializeComponent();
        }

        // >> radvirtualgrid-features-editing-block_1-cs
        private void VirtualGrid_EditorNeeded(object sender,
                Telerik.Windows.Controls.VirtualGrid.EditorNeededEventArgs e)
        {
            TextBox tb = new TextBox();

            e.Editor = tb;
            tb.Text = String.Format("{0}.{1}", e.RowIndex, e.ColumnIndex);
            e.EditorProperty = TextBox.TextProperty;
        }
        // << radvirtualgrid-features-editing-block_1-cs

        // >> radvirtualgrid-features-editing-block_2-cs
        private void VirtualGrid_EditorValueChanged(object sender,
                Telerik.Windows.Controls.VirtualGrid.CellValueEventArgs e)
        {

        }
        // << radvirtualgrid-features-editing-block_2-cs

        // >> radvirtualgrid-features-editing-block_3-cs
        private void VirtualGrid_CellEditEnded_1(object sender, CellEditEndedEventArgs e)
        {

        }
        // << radvirtualgrid-features-editing-block_3-cs

        // >> radvirtualgrid-features-editing-block_4-cs
        private void VirtualGrid_CellEditEnded(object sender,
                Telerik.Windows.Controls.VirtualGrid.CellValueEventArgs e)
        {
            this.VirtualGrid.PushCellValue(e.RowIndex, e.ColumnIndex, e.Value);
        }
        // << radvirtualgrid-features-editing-block_4-cs

    }
}