using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class HowToIterateThroughTreeviewitems : Window
    {

        public HowToIterateThroughTreeviewitems()
        {
            this.InitializeComponent();
        }

        private void WireUpLoaded()
        {
            // >> radtreeview-how-to-iterate-through-treeviewitems-block_1-cs
            this.Loaded += new RoutedEventHandler(IterateTreeViewItems_Loaded);
            // << radtreeview-how-to-iterate-through-treeviewitems-block_1-cs
        }

        // >> radtreeview-how-to-iterate-through-treeviewitems-block_3-cs
        private void IterateTreeViewItems_Loaded(object sender, RoutedEventArgs e)
        {
            this.GetContainers();
        }

        private void GetContainers()
        {
            // gets all nodes from the TreeView  
            Collection<RadTreeViewItem> allTreeContainers = GetAllItemContainers(this.radTreeView);
            // gets all nodes (recursively) for the first node  
            RadTreeViewItem firstNode = this.radTreeView.ItemContainerGenerator.ContainerFromIndex(0) as RadTreeViewItem;
            if (firstNode != null)
            {
                Collection<RadTreeViewItem> firstNodeContainers = GetAllItemContainers(firstNode);
            }
        }

        private Collection<RadTreeViewItem> GetAllItemContainers(ItemsControl itemsControl)
        {
            Collection<RadTreeViewItem> allItems = new Collection<RadTreeViewItem>();
            for (int i = 0; i < itemsControl.Items.Count; i++)
            {
                // try to get the item Container  
                RadTreeViewItem childItemContainer = itemsControl.ItemContainerGenerator.ContainerFromIndex(i) as RadTreeViewItem;
                // the item container maybe null if it is still not generated from the runtime  
                if (childItemContainer != null)
                {
                    allItems.Add(childItemContainer);
                    Collection<RadTreeViewItem> childItems = GetAllItemContainers(childItemContainer);
                    foreach (RadTreeViewItem childItem in childItems)
                    {
                        allItems.Add(childItem);
                    }
                }
            }
            return allItems;
        }
        // << radtreeview-how-to-iterate-through-treeviewitems-block_3-cs

        // >> radtreeview-how-to-iterate-through-treeviewitems-block_5-cs
        private void IterateTreeViewItems_Loaded2(object sender, RoutedEventArgs e)
        {
            this.GetContainers2();
        }

        private void GetContainers2()
        {
            // gets all nodes from the TreeView  
            Collection<RadTreeViewItem> allTreeContainers = GetAllItemContainers2(this.radTreeView);
            // gets all nodes (recursively) for the first node  
            RadTreeViewItem firstNode = this.radTreeView.ItemContainerGenerator.ContainerFromIndex(0) as RadTreeViewItem;
            if (firstNode != null)
            {
                Collection<RadTreeViewItem> firstNodeContainers = GetAllItemContainers2(firstNode);
            }
        }

        private Collection<RadTreeViewItem> GetAllItemContainers2(System.Windows.Controls.ItemsControl itemsControl)
        {
            Collection<RadTreeViewItem> allItems = new Collection<RadTreeViewItem>();
            for (int i = 0; i < itemsControl.Items.Count; i++)
            {
                // try to get the item Container  
                RadTreeViewItem childItemContainer = itemsControl.ItemContainerGenerator.ContainerFromIndex(i) as RadTreeViewItem;
                // the item container maybe null if it is still not generated from the runtime  
                if (childItemContainer != null)
                {
                    allItems.Add(childItemContainer);
                    Collection<RadTreeViewItem> childItems = GetAllItemContainers2(childItemContainer);
                    foreach (RadTreeViewItem childItem in childItems)
                    {
                        allItems.Add(childItem);
                    }
                }
            }
            return allItems;
        }
        // << radtreeview-how-to-iterate-through-treeviewitems-block_5-cs

    }
}