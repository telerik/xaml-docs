using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using System.Windows.Data;
using System.ComponentModel;

namespace WpfApplication.SamplesCS.ListBox
{
    public partial class GroupItems : Window
    {
        public GroupItems()
        {
            this.InitializeComponent();
        }
    }

    namespace GroupItemsNS
    {
        // >> radlistbox-group-items-block_1-cs
        public class Item
        {
            public string Group { get; set; }
            public string Name { get; set; }
        }
        // << radlistbox-group-items-block_1-cs

        public class ViewModel
        {
            // >> radlistbox-group-items-block_2-cs
            public ObservableCollection<Item> Collection { get; set; }
            public CollectionViewSource CollectionView { get; set; }
            public ViewModel()
            {
                this.Collection = new ObservableCollection<Item>
            {
                new Item { Group = "GroupA", Name = "Item 1" },
                new Item { Group = "GroupA", Name = "Item 2" },
                new Item { Group = "GroupA", Name = "Item 3" },
                new Item { Group = "GroupA", Name = "Item 4" },
                new Item { Group = "GroupA", Name = "Item 5" },
                new Item { Group = "GroupA", Name = "Item 6" },
                new Item { Group = "GroupB", Name = "Item 1" },
                new Item { Group = "GroupB", Name = "Item 2" },
                new Item { Group = "GroupB", Name = "Item 3" }
            };
                var view = new CollectionViewSource();
                view.GroupDescriptions.Add(new PropertyGroupDescription("Group"));
                view.Source = Collection;
                CollectionView = view;
            }
            // << radlistbox-group-items-block_2-cs
        }
    }
}