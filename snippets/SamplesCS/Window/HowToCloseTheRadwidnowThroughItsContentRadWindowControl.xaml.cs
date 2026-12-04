using Telerik.Windows.Controls;
using System.Windows;

namespace RadWindowSamples
{
    public partial class RadWindowControl2 : RadWindow
    {
        public RadWindowControl2()
        {
            this.InitializeComponent();
        }

        // >> radwindow-how-to-close-the-radwidnow-through-its-content-block_6-cs
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            RadWindow window = this.ParentOfType<RadWindow>();
            window.Close();
        }
        // << radwindow-how-to-close-the-radwidnow-through-its-content-block_6-cs

    }
}
