using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RadWindowCode
{
    public partial class HowToCloseTheRadwidnowThroughItsContent : Window
    {
        public HowToCloseTheRadwidnowThroughItsContent()
        {
            this.InitializeComponent();
        }

        // >> radwindow-how-to-close-the-radwidnow-through-its-content-block_3-cs
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        // << radwindow-how-to-close-the-radwidnow-through-its-content-block_3-cs
        class Wrapper : Window
        {
            // >> radwindow-how-to-close-the-radwidnow-through-its-content-block_6-cs
            private void Button_Click(object sender, RoutedEventArgs e)
            {
                RadWindow window = this.ParentOfType<RadWindow>();
                window.Close();
            }
            // << radwindow-how-to-close-the-radwidnow-through-its-content-block_6-cs
        }
    }
}