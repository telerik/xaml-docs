using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel;
using System;

namespace WpfApplication.SamplesCS.TreeView
{
    public class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }

    public partial class HowToHowtoExapandSelectItemWithLodEnabledTreeview : Window
    {
        public HowToHowtoExapandSelectItemWithLodEnabledTreeview()
        {
            this.InitializeComponent();
        }

        // >> radtreeview-how-to-howto-exapand-select-item-with-lod-enabled-treeview-block_3-cs
        public class DataItem : ViewModelBase
        {
            private string title;
            private List<DataItem> children;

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
                        this.OnPropertyChanged("Title");
                    }
                }
            }

            public List<DataItem> Children
            {
                get
                {
                    return this.children;
                }
            }
        }
        // << radtreeview-how-to-howto-exapand-select-item-with-lod-enabled-treeview-block_3-cs

        public class DataItem2
        {
            public string Title { get; set; }
            private List<DataItem> children;

            // >> radtreeview-how-to-howto-exapand-select-item-with-lod-enabled-treeview-block_6-cs
            public List<DataItem> Children2
            {
                get
                {
                    if (this.children == null)
                    {
                        this.children = new List<DataItem>();
                        for (int i = 0; i < 5; i++)
                        {
                            DataItem item = new DataItem() { Title = string.Format("{0}.{1}", this.Title, i) };
                            this.children.Add(item);
                        }
                    }
                    return this.children;
                }
            }
            // << radtreeview-how-to-howto-exapand-select-item-with-lod-enabled-treeview-block_6-cs
        }

        private void PopulateTreeView()
        {
            // >> radtreeview-how-to-howto-exapand-select-item-with-lod-enabled-treeview-block_5-cs
            this.treeView.ItemsSource = Enumerable.Range(1, 10).Select(i => new DataItem()
            {
                Title = string.Format("Item {0}", i)
            }).ToList();
            // << radtreeview-how-to-howto-exapand-select-item-with-lod-enabled-treeview-block_5-cs
        }

        // >> radtreeview-how-to-howto-exapand-select-item-with-lod-enabled-treeview-block_8-cs
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            string[] headerAndIndexes = this.userInput.Text.Split(' ');
            string[] indexes = headerAndIndexes.LastOrDefault().Split('.');
            bool areIndexesValid = false;
            int i;

            if (headerAndIndexes != null && indexes != null)
            {
                foreach (string index in indexes)
                {
                    areIndexesValid = int.TryParse(index, out i);
                }

                if (headerAndIndexes.FirstOrDefault().Contains("Item") && areIndexesValid)
                {
                    RadTreeViewItem item = this.treeView.GetItemByPath(this.GenetatePath(this.userInput.Text));
                    if (item != null)
                    {
                        item.IsSelected = true;
                        item.IsExpanded = true;
                    }
                }
            }
        }

        private string GenetatePath(string itemToExpand)
        {
            string path = string.Empty;
            string buffer;
            string[] header = itemToExpand.Split(' ');
            string[] indexes = header.LastOrDefault().Split('.');

            header[0] = string.Format("{0} {1}", header[0], indexes[0]);
            path = string.Format("{0}\\", header[0]);

            for (int i = 1; i < indexes.Length; i++)
            {
                buffer = string.Format("{0}.{1}", header[0], indexes[i]);
                header[0] = buffer;
                path += string.Format("{0}\\", buffer);
            }
            return path.TrimEnd('\\');
        }
        // << radtreeview-how-to-howto-exapand-select-item-with-lod-enabled-treeview-block_8-cs

    }
}