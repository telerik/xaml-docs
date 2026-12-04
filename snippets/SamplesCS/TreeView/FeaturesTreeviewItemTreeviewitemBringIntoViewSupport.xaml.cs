using Telerik.Windows.Controls;
using System;
using System.Windows;
using System.Windows.Media;
using System.Linq;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class FeaturesTreeviewItemTreeviewitemBringIntoViewSupport : Window
    {
        private List<MyViewModel> dataSource;

        public class MyViewModel
        {
            public int Id { get; protected set; }
            public string Title { get; set; }
        }

        public FeaturesTreeviewItemTreeviewitemBringIntoViewSupport()
        {
            this.InitializeComponent();
        }
        class Wrapper
        {

            RadTreeViewItem radTreeViewItem;

            // >> radtreeview-features-treeview-item-treeviewitem-bring-into-view-support-block_2-cs
            public class MyViewModel
            {
                private static int idCounter;
                private string title;
                public MyViewModel()
                {
                    this.Id = idCounter++;
                }
                public int Id
                {
                    get;
                    protected set;
                }
                public String Title
                {
                    get
                    {
                        return this.title;
                    }
                    set
                    {
                        if (this.title != value)
                        {
                            this.title = value;
                        }
                    }
                }
            }
            //.....
            public void SetSource()
            {
                radTreeViewItem.ItemsSource = Enumerable.Range(1, 40).Select(i => new MyViewModel()
                {
                    Title = "Item " + i
                }).ToList();
            }
            // << radtreeview-features-treeview-item-treeviewitem-bring-into-view-support-block_2-cs
        }
        // >> radtreeview-features-treeview-item-treeviewitem-bring-into-view-support-block_4-cs
        private void BringItemIntoView()
        {
            this.RadTreeViewItem.BringIndexIntoView(20);
        }
        // << radtreeview-features-treeview-item-treeviewitem-bring-into-view-support-block_4-cs

        // >> radtreeview-features-treeview-item-treeviewitem-bring-into-view-support-block_6-cs
        private void BringItemIntoView2()
        {
            MyViewModel viewModel = dataSource.First(v => v.Title == "Item 20");
            this.RadTreeViewItem.BringItemIntoView(viewModel);
        }
        // << radtreeview-features-treeview-item-treeviewitem-bring-into-view-support-block_6-cs

        // >> radtreeview-features-treeview-item-treeviewitem-bring-into-view-support-block_9-cs
        public class MainViewModel : ObservableCollection<DataItem>
        {
            public MainViewModel()
            {
                for (int i = 0; i < 25; i++)
                {
                    DataItem item = new DataItem() { Name = String.Format("Item {0}", i) };
                    for (int j = 0; j < 3; j++)
                    {
                        item.Children.Add(new DataItem { Name = String.Format("Item {0}.{1}", i, j) });
                    }
                    this.Add(item);
                }
            }
        }

        public class DataItem
        {
            public string Name { get; set; }
            public ObservableCollection<DataItem> Children { get; set; }

            public DataItem()
            {
                this.Children = new ObservableCollection<DataItem>();
            }
        }
        // << radtreeview-features-treeview-item-treeviewitem-bring-into-view-support-block_9-cs

        private void BringPathIntoViewMethod()
        {
            // >> radtreeview-features-treeview-item-treeviewitem-bring-into-view-support-block_11-cs
            string path = "Item 10\\Item 10.1";
            myTreeView.BringPathIntoView(path);
            // << radtreeview-features-treeview-item-treeviewitem-bring-into-view-support-block_11-cs
        }

        private void BringPathIntoViewWithOffsetMethod()
        {
            // >> radtreeview-features-treeview-item-treeviewitem-bring-into-view-support-block_13-cs
            string path = "Item 10\\Item 10.1";
            myTreeView.BringPathIntoView(path, new Point(0, 100));
            // << radtreeview-features-treeview-item-treeviewitem-bring-into-view-support-block_13-cs
        }

    }
}