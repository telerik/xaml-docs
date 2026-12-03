using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Virtualgrid
{
    public partial class FeaturesHeaders : Window
    {
        public FeaturesHeaders()
        {
            this.InitializeComponent();
        }

        // >> radvirtualgrid-features-headers-block_1-cs
        private void VirtualGrid_HeaderSizeNeeded(object sender, Telerik.Windows.Controls.VirtualGrid.HeaderSizeEventArgs e)
        {
            if (e.HeaderOrientation == Telerik.Windows.Controls.VirtualGrid.VirtualGridOrientation.Horizontal)
            {
                if (e.Index % 2 == 0)
                {
                    e.SizeUnit = Telerik.Windows.Controls.VirtualGrid.HeaderSizeUnit.Star;
                }
                else
                {
                    e.Size = 130;
                }
            }
        }
        // << radvirtualgrid-features-headers-block_1-cs

    }
}