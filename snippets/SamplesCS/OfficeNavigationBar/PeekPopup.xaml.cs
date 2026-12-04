using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.OfficeNavigationBar;

namespace WpfApplication.SamplesCS.OfficeNavigationBar
{
    public partial class PeekPopup : Window
    {
        public PeekPopup()
        {
            this.InitializeComponent();
        }

        private void Block2Method()
        {
            // >> radofficenavigationbar-peek-popup-block_2-cs
            this.radOfficeNavigationBar.IsPeekPopupEnabled = true;
            // << radofficenavigationbar-peek-popup-block_2-cs
        }

        // >> radofficenavigationbar-peek-popup-block_7-cs
        private void radOfficeNavigationBar_PeekPopupOpening(object sender, PeekPopupOpeningEventArgs e)
        {
            if (e.OfficeNavigationBarItem.Content.ToString() == "Mail")
            {
                e.Cancel = true;
            }
        }
        // << radofficenavigationbar-peek-popup-block_7-cs

    }
}