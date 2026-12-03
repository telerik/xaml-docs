using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class FeaturesLoadOnDemand : Window
    {
        public FeaturesLoadOnDemand()
        {
            this.InitializeComponent();
        }

        // >> radtreeview-features-load-on-demand-block_3-cs
        private void EnableLoadOnDemand(RadTreeViewItem radTreeViewItem)
        {
            radTreeViewItem.IsLoadOnDemandEnabled = true;
        }
        // << radtreeview-features-load-on-demand-block_3-cs

        // >> radtreeview-features-load-on-demand-block_6-cs
        private void RadTreeViewItem_LoadOnDemand(object sender, Telerik.Windows.RadRoutedEventArgs e)
        {
            // get the clicked Item
            RadTreeViewItem clickedItem = sender as RadTreeViewItem;
            // add the new items
            RadTreeViewItem newItem = new RadTreeViewItem()
            {
                Header = "Soccer"
            };
            clickedItem.Items.Add(newItem);
        }
        // << radtreeview-features-load-on-demand-block_6-cs

        // >> radtreeview-features-load-on-demand-block_9-cs
        private void radTreeView_LoadOnDemand(object sender, RadRoutedEventArgs e)
        {
            // get the treeview
            Telerik.Windows.Controls.RadTreeView tree = sender as Telerik.Windows.Controls.RadTreeView;
            // get the clicked Item
            RadTreeViewItem clickedItem = e.OriginalSource as RadTreeViewItem;
            // add the new items
            RadTreeViewItem newItem = new RadTreeViewItem()
            {
                Header = "New Item"
            };
            clickedItem.Items.Add(newItem);
            clickedItem.IsLoadOnDemandEnabled = false;
        }
        // << radtreeview-features-load-on-demand-block_9-cs

    }
}