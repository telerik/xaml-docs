using Telerik.Windows.Controls;
using System.Windows;

namespace RadWindowSamples
{
    public partial class RadWindowControl3 : RadWindow
    {
        public RadWindowControl3()
        {
            this.InitializeComponent();
        }

        // >> radwindow-how-to-use-keyboard-to-get-user-response-block_2-cs
        private void OnButtonAcceptClicked(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
            this.Close();
        }
        private void OnButtonCancelClicked(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
        // << radwindow-how-to-use-keyboard-to-get-user-response-block_2-cs

    }
}
