using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RadWindowCode
{
    public partial class FeaturesResizing : Window
    {
        public FeaturesResizing()
        {
            this.InitializeComponent();
        }

        private void DisableResizing()
        {
            // >> radwindow-features-resizing-block_1-cs
            RadWindow radWindow = new RadWindow();
            radWindow.ResizeMode = ResizeMode.NoResize;
            // << radwindow-features-resizing-block_1-cs
        }

    }
}