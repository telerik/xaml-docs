using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System;
using System.Linq;
using WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToWcfServiceModel;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class HowToBindWcfServiceLoadOnDemand : Window
    {
        public HowToBindWcfServiceLoadOnDemand()
        {
            this.InitializeComponent();
        }

        // >> radtreeview-how-to-bind-wcf-service-load-on-demand-block_3-cs
        public class TableItem
        {
            public TableItem()
            {
                this.Children = new List<TableItem>();
            }
            public int Id
            {
                get;
                set;
            }
            public int ParentId
            {
                get;
                set;
            }
            public string Text
            {
                get;
                set;
            }
            public List<TableItem> Children
            {
                get;
                set;
            }
        }
        // << radtreeview-how-to-bind-wcf-service-load-on-demand-block_3-cs

        // >> radtreeview-how-to-bind-wcf-service-load-on-demand-block_7-cs
        public class HierarchicalDataSource : ObservableCollection<TableItem>
        {
            // This list holds all the items that come from the web service result
            private List<TableItem> unsortedList = new List<TableItem>();
            public HierarchicalDataSource()
            {
                SampleWcfServiceClient serviceClient = new SampleWcfServiceClient();
                serviceClient.LoadHierarchicalDataCompleted += new EventHandler<LoadHierarchicalDataCompletedEventArgs>(serviceClient_LoadHierarchicalDataCompleted);
                serviceClient.LoadHierarchicalDataAsync();
            }
            private void serviceClient_LoadHierarchicalDataCompleted(object sender, LoadHierarchicalDataCompletedEventArgs e)
            {
                // transfer all the items from the result to the unsorted list
                foreach (TableItem item in e.Result)
                {
                    TableItem genericItem = new TableItem()
                    {
                        Text = item.Text,
                        Id = item.Id,
                        ParentId = item.ParentId
                    };
                    this.unsortedList.Add(genericItem);
                }
                // Get all the first level nodes.
                var rootNodes = this.unsortedList.Where(x => x.ParentId == 0);
                // Foreach root node, get all its children and add the node to the HierarchicalDataSource.
                // see below how the FindChildren method works
                foreach (TableItem node in rootNodes)
                {
                    this.FindChildren(node);
                    this.Add(node);
                }
            }

            // >> radtreeview-how-to-bind-wcf-service-load-on-demand-block_9-cs
            private void FindChildren(TableItem item)
            {
                // find all the children of the item
                var children = unsortedList.Where(x => x.ParentId == item.Id && x.Id != item.Id);
                // add the child to the item's children collection and call the FindChildren recursively, in case the child has children
                foreach (TableItem child in children)
                {
                    // By not calling iteratively FindChildren() here we prevent
                    // the automatic loading of all items in the data
                    // source and load only the next level in the hierarchy
                    item.Children.Add(child);
                }
            }
            // << radtreeview-how-to-bind-wcf-service-load-on-demand-block_9-cs

            // >> radtreeview-how-to-bind-wcf-service-load-on-demand-block_11-cs
            public void LoadItemChildren(TableItem item)
            {
                foreach (TableItem i in item.Children)
                {
                    FindChildren(i);
                }
            }
            // << radtreeview-how-to-bind-wcf-service-load-on-demand-block_11-cs
        }
        // << radtreeview-how-to-bind-wcf-service-load-on-demand-block_7-cs

        // >> radtreeview-how-to-bind-wcf-service-load-on-demand-block_14-cs
        private void radTreeView_Expanded(object sender, Telerik.Windows.RadRoutedEventArgs e)
        {
            Telerik.Windows.Controls.RadTreeView tree = sender as Telerik.Windows.Controls.RadTreeView;
            RadTreeViewItem item = e.OriginalSource as RadTreeViewItem;
            if ((tree != null) && (item != null))
            {
                // Load the next level from the data hierarchy
                HierarchicalDataSource source = this.Resources["Source"] as HierarchicalDataSource;
                TableItem ti = item.DataContext as TableItem;
                if ((ti != null) && (source != null))
                {
                    source.LoadItemChildren(ti);
                }
            }
        }
        // << radtreeview-how-to-bind-wcf-service-load-on-demand-block_14-cs

    }
    class HierarchicalDataSource
    {
    }
}

namespace WpfApplication.SamplesCS.TreeView.HowToBindWcfServiceLoadOnDemandStage1
{
    using TableItem = WpfApplication.SamplesCS.TreeView.HowToBindWcfServiceLoadOnDemand.TableItem;
    using System.Collections.ObjectModel;

    // >> radtreeview-how-to-bind-wcf-service-load-on-demand-block_5-cs
    public class HierarchicalDataSource : ObservableCollection<TableItem>
    {
        public HierarchicalDataSource()
        {
        }
    }
    // << radtreeview-how-to-bind-wcf-service-load-on-demand-block_5-cs
}