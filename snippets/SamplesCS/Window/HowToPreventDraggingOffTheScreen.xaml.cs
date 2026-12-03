using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RadWindowCode
{
    public partial class HowToPreventDraggingOffTheScreen : Window
    {
        public HowToPreventDraggingOffTheScreen()
        {
            this.InitializeComponent();
        }

        private void RestrictDragging()
        {
            // >> radwindow-how-to-prevent-dragging-off-the-screen-block_1-cs
            RadWindow radWindow = new RadWindow();
            radWindow.IsRestricted = true;
            // << radwindow-how-to-prevent-dragging-off-the-screen-block_1-cs
        }

    }
}