using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RadWindowCode
{
    public partial class FeaturesModalWindows : Window
    {
        public FeaturesModalWindows()
        {
            this.InitializeComponent();
        }

        private void ShowNonModalWindow()
        {
            // >> radwindow-features-modal-windows-block_1-cs
            RadWindow radWindow = new RadWindow();
            radWindow.Show();
            // << radwindow-features-modal-windows-block_1-cs
        }

        private void ShowModalWindow()
        {
            // >> radwindow-features-modal-windows-block_3-cs
            RadWindow radWindow = new RadWindow();
            radWindow.ShowDialog();
            // << radwindow-features-modal-windows-block_3-cs
        }

    }
}