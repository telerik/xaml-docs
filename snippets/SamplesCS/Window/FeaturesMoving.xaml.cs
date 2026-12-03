using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RadWindowCode
{
    public partial class FeaturesMoving : Window
    {
        public FeaturesMoving()
        {
            this.InitializeComponent();
        }

        private void DisableMoving()
        {
            // >> radwindow-features-moving-block_1-cs
            RadWindow radWindow = new RadWindow();
            radWindow.CanMove = false;
            // << radwindow-features-moving-block_1-cs
        }

    }
}