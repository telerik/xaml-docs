using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class FeaturesTreeviewItemFeautresTreeviewitemExpandingAndCollapsingItems : Window
    {
        public FeaturesTreeviewItemFeautresTreeviewitemExpandingAndCollapsingItems()
        {
            this.InitializeComponent();
        }

        // >> radtreeview-features-treeview-item-feautres-treeviewitem-expanding-and-collapsing-items-block_2-cs
        private void ExpandTreeViewItem()
        {
            radTreeViewItem.IsExpanded = true;
        }
        private void CollapseTreeViewItem()
        {
            radTreeViewItem.IsExpanded = false;
        }
        // << radtreeview-features-treeview-item-feautres-treeviewitem-expanding-and-collapsing-items-block_2-cs

        // >> radtreeview-features-treeview-item-feautres-treeviewitem-expanding-and-collapsing-items-block_4-cs
        private void ExpandAllTreeViewItems()
        {
            radTreeView.ExpandAll();
        }
        private void CollapseAllTreeViewItems()
        {
            radTreeView.CollapseAll();
        }
        // << radtreeview-features-treeview-item-feautres-treeviewitem-expanding-and-collapsing-items-block_4-cs

        private void SetSingleExpandPath()
        {
            // >> radtreeview-features-treeview-item-feautres-treeviewitem-expanding-and-collapsing-items-block_7-cs
            radTreeView.IsSingleExpandPath = true;
            // << radtreeview-features-treeview-item-feautres-treeviewitem-expanding-and-collapsing-items-block_7-cs
        }

        // >> radtreeview-features-treeview-item-feautres-treeviewitem-expanding-and-collapsing-items-block_10-cs
        private void ExpandItemByPath()
        {
            string path = "Sport Categories|Cycling|Indoor Cycling";
            radTreeView.ExpandItemByPath(path, "|");
        }
        // << radtreeview-features-treeview-item-feautres-treeviewitem-expanding-and-collapsing-items-block_10-cs

        // >> radtreeview-features-treeview-item-feautres-treeviewitem-expanding-and-collapsing-items-block_12-cs
        private void ExpandItemByPath2()
        {
            string path = "Sport Categories|Cycling|Indoor Cycling";
            radTreeView.PathSeparator = "|";
            radTreeView.ExpandItemByPath(path);
        }
        // << radtreeview-features-treeview-item-feautres-treeviewitem-expanding-and-collapsing-items-block_12-cs

        // >> radtreeview-features-treeview-item-feautres-treeviewitem-expanding-and-collapsing-items-block_18-cs
        private void ExpandOnSingleClick()
        {
            radTreeView.IsExpandOnSingleClickEnabled = true;
        }
        private void ExpandOnDoubleClick()
        {
            radTreeView.IsExpandOnDblClickEnabled = true;
        }
        // << radtreeview-features-treeview-item-feautres-treeviewitem-expanding-and-collapsing-items-block_18-cs

        private void radTreeView_PreviewExpanded(object sender, RadRoutedEventArgs e)
        {
        }
        private void radTreeView_Expanded(object sender, RadRoutedEventArgs e)
        {
        }
        private void radTreeView_PreviewCollapsed(object sender, RadRoutedEventArgs e)
        {
        }
        private void radTreeView_Collapsed(object sender, RadRoutedEventArgs e)
        {
        }

    }
}