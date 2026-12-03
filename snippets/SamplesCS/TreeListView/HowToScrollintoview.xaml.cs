using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Windows.Controls;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.TreeListView
{
    public partial class HowToScrollintoview : Window
    {
        public HowToScrollintoview()
        {
            this.InitializeComponent();
        }

        private DateTime listBringStart;
        private ObservableCollection<DataItem> list;

        public partial class Example
        {
            private RadTreeListView treeList;
            private void InitializeComponent() { }
        }

        // >> radtreelistview-how-to-scrollintoview-block_2-cs

        public class DataItem : ViewModelBase
        {
            private string name;
            public string Name
            {
                get { return this.name; }
                set
                {
                    if (this.name != value)
                    {
                        this.name = value;
                        this.OnPropertyChanged("Name");
                    }
                }
            }

            private ObservableCollection<DataItem> children;
            public ObservableCollection<DataItem> Children
            {
                get
                {
                    if (children == null)
                    {
                        children = new ObservableCollection<DataItem>();
                        for (int i = 0; i < 100; i++)
                        {
                            DataItem item = new DataItem() { Name = this.Name + "." + i };
                            children.Add(item);
                        }
                    }
                    return children;
                }
            }

            public bool IsExpandable
            {
                get
                {
                    return true;
                }
            }
        }
        // << radtreelistview-how-to-scrollintoview-block_2-cs

        // >> radtreelistview-how-to-scrollintoview-block_4-cs

        public partial class Example : UserControl
        {
            DateTime listBringStart;
            private ObservableCollection<DataItem> list;

            public Example()
            {
                InitializeComponent();
                this.LoadData();
            }

            private void LoadData()
            {
                list = new ObservableCollection<DataItem>();
                for (int i = 0; i < 100; i++)
                {
                    DataItem root = new DataItem() { Name = "Item " + i };
                    list.Add(root);
                }
                this.treeList.ItemsSource = list;
            }
        }
        // << radtreelistview-how-to-scrollintoview-block_4-cs

        // >> radtreelistview-how-to-scrollintoview-block_6-cs

        private void RadButton_Click_1(object sender, RoutedEventArgs e)
        {
            this.listBringStart = DateTime.Now;
            this.ScrollIntoViewRecursive(0, list[85]);
        }

        private void ScrollIntoViewRecursive(int level, DataItem item)
        {
            if (level >= 20)
            {
                MessageBox.Show(DateTime.Now.Subtract(this.listBringStart).TotalSeconds.ToString() + " sec.");
                return;
            }
            var newItem = item.Children[85];
            this.treeList.ScrollIntoViewAsync(item, (f) => { ScrollIntoViewRecursive(++level, newItem); }, true);
        }
        // << radtreelistview-how-to-scrollintoview-block_6-cs

        // >> radtreelistview-how-to-scrollintoview-block_8-cs

        private void RadButton_Click_2(object sender, RoutedEventArgs e)
        {
            DateTime startTime = DateTime.Now;

            DataItem start = this.list[85];
            for (int i = 0; i < 20; i++)
            {
                this.treeList.ExpandHierarchyItem(start);
                start = start.Children[85];
            }
            this.treeList.ScrollIntoView(start, false);
            this.treeList.SelectedItems.Add(start);
            DateTime end = DateTime.Now;
            MessageBox.Show(end.Subtract(startTime).TotalSeconds.ToString() + " sec.");
        }
        // << radtreelistview-how-to-scrollintoview-block_8-cs

    }
}