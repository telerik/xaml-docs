using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RadWindowCode
{
    public partial class FeaturesClosing : Window
    {
        public FeaturesClosing()
        {
            this.InitializeComponent();
        }

        private void ShowAndCloseWindow()
        {
            // >> radwindow-features-closing-block_1-cs
            RadWindow radWindow = new RadWindow();
            radWindow.Show();
            //...
            radWindow.Close();
            // << radwindow-features-closing-block_1-cs
        }

        private void PreventWindowClose()
        {
            // >> radwindow-features-closing-block_3-cs
            RadWindow radWindow = new RadWindow();
            radWindow.CanClose = false;
            // << radwindow-features-closing-block_3-cs
        }

        // >> radwindow-features-closing-block_5-cs
        private void RadWindow_PreviewClosed(object sender, WindowPreviewClosedEventArgs e)
        {
            e.Cancel = true;
        }
        // << radwindow-features-closing-block_5-cs

    }
}