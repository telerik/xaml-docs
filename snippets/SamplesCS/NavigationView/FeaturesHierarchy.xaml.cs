using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.NavigationView
{
    public partial class FeaturesHierarchy : Window
    {
        public FeaturesHierarchy()
        {
            this.InitializeComponent();
        }

        // >> radnavigationview-features-hierarchy-block_8-cs
        private void RadNavigationView_ItemExpanded(object sender, RoutedEventArgs e)
        {
            var expandedItem = (RadNavigationViewItem)e.OriginalSource;
        }
        // << radnavigationview-features-hierarchy-block_8-cs

    }
}