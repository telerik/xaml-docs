using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class FeaturesTreeviewItemFeautresTreeviewitemEnableDisableItems : Window
    {
        public FeaturesTreeviewItemFeautresTreeviewitemEnableDisableItems()
        {
            this.InitializeComponent();
        }

        // >> radtreeview-features-treeview-item-feautres-treeviewitem-enable-disable-items-block_4-cs
        private void DisableTreeViewItem()
        {
            radTreeViewItemSoccer1.IsEnabled = false;
        }
        // << radtreeview-features-treeview-item-feautres-treeviewitem-enable-disable-items-block_4-cs

        // >> radtreeview-features-treeview-item-feautres-treeviewitem-enable-disable-items-block_6-cs
        private void DisableTreeView()
        {
            radTreeView.IsEnabled = false;
        }
        // << radtreeview-features-treeview-item-feautres-treeviewitem-enable-disable-items-block_6-cs

        private void radTreeViewItemSoccer_IsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
        }

        private void WireUpIsEnabledChanged()
        {
            // >> radtreeview-features-treeview-item-feautres-treeviewitem-enable-disable-items-block_9-cs
            this.radTreeViewItemSoccer1.IsEnabledChanged += new DependencyPropertyChangedEventHandler(radTreeViewItemSoccer_IsEnabledChanged);
            // << radtreeview-features-treeview-item-feautres-treeviewitem-enable-disable-items-block_9-cs
        }

    }
}