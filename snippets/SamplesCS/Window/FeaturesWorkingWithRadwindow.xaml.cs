using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.RadWindowCode
{
    public partial class FeaturesWorkingWithRadwindow : Window
    {
        public FeaturesWorkingWithRadwindow()
        {
            this.InitializeComponent();
        }

        private void WorkWithRadWindow()
        {
            // >> radwindow-features-working-with-radwindow-block_1-cs
            RadWindow radWindow = new RadWindow();
            radWindow.Width = 400;
            radWindow.Height = 300;
            // << radwindow-features-working-with-radwindow-block_1-cs

            // >> radwindow-features-working-with-radwindow-block_3-cs
            radWindow.Show();
            // << radwindow-features-working-with-radwindow-block_3-cs

            // >> radwindow-features-working-with-radwindow-block_5-cs
            radWindow.ShowDialog();
            // << radwindow-features-working-with-radwindow-block_5-cs

            // >> radwindow-features-working-with-radwindow-block_7-cs
            Grid grid = new Grid();
            grid.Background = new SolidColorBrush(Color.FromArgb(255, 240, 255, 255));
            radWindow.Content = grid;
            // << radwindow-features-working-with-radwindow-block_7-cs

            // >> radwindow-features-working-with-radwindow-block_10-cs
            radWindow.ContentTemplate = this.Resources["WindowContentTemplate"] as DataTemplate;
            // << radwindow-features-working-with-radwindow-block_10-cs
        }

    }
}