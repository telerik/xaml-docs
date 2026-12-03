using Telerik.Windows.Controls;
using System.Windows;
using System.Linq;
using System.Collections.Generic;
using Telerik.Windows.Controls.VirtualGrid;

namespace WpfApplication.SamplesCS.Virtualgrid
{
    public partial class FeaturesCopying : Window
    {
        private IEnumerable<Club> clubsSource = Club.GetClubs();

        public FeaturesCopying()
        {
            this.InitializeComponent();
        }

        // >> radvirtualgrid-features-copying-block_1-cs
        private void VirtualGrid_Copying(object sender, VirtualGridClipboardEventArgs e)
        {
            e.Cancel = true;
        }
        // << radvirtualgrid-features-copying-block_1-cs

        // >> radvirtualgrid-features-copying-block_2-cs
        private void VirtualGrid_CopyingCellClipboardContent(object sender, VirtualGridCellClipboardEventArgs e)
        {
            if (e.Cell.ColumnIndex == 0)
            {
                var item = this.clubsSource.ElementAt(e.Cell.RowIndex);
                e.Value = string.Format("{0} {1}", item.Name, item.StadiumCapacity);
            }
        }
        // << radvirtualgrid-features-copying-block_2-cs

    }
}