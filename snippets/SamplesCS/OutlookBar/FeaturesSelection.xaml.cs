using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.OutlookBar
{
    public partial class FeaturesSelection : Window
    {
        public FeaturesSelection()
        {
            this.InitializeComponent();
        }

        // >> radoutlookbar-features-selection-block_2-cs
        private void RadOutlookBar1_SelectionChanged(object sender, RoutedEventArgs e)
        {
            RadOutlookBarItem newSelectedItem = (sender as
            RadOutlookBar).SelectedItem as RadOutlookBarItem;
        }

        private void RadOutlookBar1_PreviewSelectionChanged(object sender, Telerik.Windows.Controls.RadSelectionChangedEventArgs e)
        {
            //use the Handled property to prevent the selection           
        }
        // << radoutlookbar-features-selection-block_2-cs

    }
}