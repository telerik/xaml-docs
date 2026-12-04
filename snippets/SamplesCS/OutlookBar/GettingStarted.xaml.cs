using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.OutlookBar
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
        }

        // >> radoutlookbar-getting-started-block_4-cs
        private void RadOutlookBar1_SelectionChanged(object sender, RoutedEventArgs e)
        {
            RadOutlookBarItem newSelectedItem = (sender as RadOutlookBar).SelectedItem as RadOutlookBarItem;
        }
        // << radoutlookbar-getting-started-block_4-cs

    }
}