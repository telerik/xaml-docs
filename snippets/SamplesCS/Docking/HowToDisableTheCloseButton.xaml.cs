using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Docking
{
    public partial class HowToDisableTheCloseButton : Window
    {
        public HowToDisableTheCloseButton()
        {
            this.InitializeComponent();
        }

        // >> raddocking-how-to-disable-the-close-button-block_3-cs
        private void HideTheCloseButton()
        {
            radPane.CanUserClose = false;
        }
        // << raddocking-how-to-disable-the-close-button-block_3-cs

        // >> raddocking-how-to-disable-the-close-button-block_5-cs
        private void radDocking_PreviewClose(object sender, Telerik.Windows.Controls.Docking.StateChangeEventArgs e)
        {
            e.Handled = true;
        }
        // << raddocking-how-to-disable-the-close-button-block_5-cs
    }
}