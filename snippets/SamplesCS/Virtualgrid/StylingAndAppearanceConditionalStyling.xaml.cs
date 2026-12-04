using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.Virtualgrid
{
    public partial class StylingAndAppearanceConditionalStyling : Window
    {
        public StylingAndAppearanceConditionalStyling()
        {
            this.InitializeComponent();
        }

        // >> radvirtualgrid-styling-and-appearance-conditional-styling-block_1-cs
        private void VirtualGrid_OverlayBrushesNeeded(object sender,
                Telerik.Windows.Controls.VirtualGrid.OverlayBrushesEventArgs e)
        {
            e.Brushes.Add(Brushes.Red);
            e.Brushes.Add(Brushes.Yellow);
        }
        // << radvirtualgrid-styling-and-appearance-conditional-styling-block_1-cs

        // >> radvirtualgrid-styling-and-appearance-conditional-styling-block_2-cs
        private void VirtualGrid_CellDecorationsNeeded(object sender,
                Telerik.Windows.Controls.VirtualGrid.CellDecorationEventArgs e)
        {
            if (e.ColumnIndex % 2 == 0)
            {
                e.Background = Brushes.Red;
            }
            else
            {
                e.Background = Brushes.Yellow;
                e.Foreground = Brushes.Red;
                e.CellTextAlignment = TextAlignment.Right;
            }
        }
        // << radvirtualgrid-styling-and-appearance-conditional-styling-block_2-cs

    }
}