using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.OfficeNavigationBar
{
    public partial class DisplayModes : Window
    {
        public DisplayModes()
        {
            this.InitializeComponent();
        }

        private void Block2Method()
        {
            // >> radofficenavigationbar-display-modes-block_2-cs
            this.radOfficeNavigationBar.IsInCompactMode = true;
            // << radofficenavigationbar-display-modes-block_2-cs
        }

    }
}