using Telerik.Windows.Controls;
using System.Windows;
using System.Globalization;
using System;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Windows.Data;
using System.Linq;

namespace WpfApplication.SamplesCS.TreeView
{
    class HierarchyConverter
    { }

    public partial class HowToBindToSelfReferencingData : Window
    {
        public HowToBindToSelfReferencingData()
        {
            this.InitializeComponent();
        }

        // >> radtreeview-how-to-bind-to-self-referencing-data-block_1-cs
        public class DataItem
        {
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

            public DataItemCollection OwnerCollection
            {
                get;
                protected set;
            }

            internal void SetOwnerCollection(DataItemCollection collection)
            {
                this.OwnerCollection = collection;
            }
        }
        // << radtreeview-how-to-bind-to-self-referencing-data-block_1-cs

        // >> radtreeview-how-to-bind-to-self-referencing-data-block_3-cs
        public class DataItemCollection : ObservableCollection<DataItem>
        {
            public DataItemCollection()
                : base()
            {
            }

            public DataItemCollection(IEnumerable<DataItem> collection)
                : base(collection)
            {
            }

            public DataItem AssociatedItem
            {
                get;
                protected set;
            }

            public void SetAssociatedItem(DataItem item)
            {
                this.AssociatedItem = item;
            }

            protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
            {
                base.OnCollectionChanged(e);
                if (e.Action == NotifyCollectionChangedAction.Add)
                {
                    foreach (DataItem item in e.NewItems)
                    {
                        if (this.AssociatedItem != null && item.ParentId != this.AssociatedItem.Id)
                        {
                            item.ParentId = this.AssociatedItem.Id;
                        }
                    }
                }
            }
        }
        // << radtreeview-how-to-bind-to-self-referencing-data-block_3-cs

        // >> radtreeview-how-to-bind-to-self-referencing-data-block_8-cs
        public class HierarchyConverter : IValueConverter
        {
            public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            {
                // We are binding an item
                DataItem item = value as DataItem;
                if (item != null)
                {
                    var children = item.OwnerCollection.Where(i => i.ParentId == item.Id);
                    var collection = new DataItemCollection(children);
                    collection.SetAssociatedItem(item);
                    return collection;
                }

                // We are binding the treeview
                DataItemCollection items = value as DataItemCollection;
                if (items != null)
                {
                    var children = items.Where(i => i.ParentId == 0);
                    return new DataItemCollection(children);
                }
                return null;
            }

            public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            {
                throw new NotImplementedException();
            }
        }
        // << radtreeview-how-to-bind-to-self-referencing-data-block_8-cs

        // >> radtreeview-how-to-bind-to-self-referencing-data-block_10-cs
        public void SetDataContext()
        {
            var source = new DataItemCollection()
            {
                    new DataItem () { Text = "Item 1", Id = 1, ParentId = 0 },
                    new DataItem () { Text = "Item 2", Id = 2, ParentId = 0 },
                    new DataItem () { Text = "Item 3", Id = 3, ParentId = 0 },
                    new DataItem () { Text = "Item 1.1", Id = 5, ParentId = 1 },
                    new DataItem () { Text = "Item 1.2", Id = 6, ParentId = 1 },
                    new DataItem () { Text = "Item 1.3", Id = 7, ParentId = 1 },
                    new DataItem () { Text = "Item 2.1", Id = 8, ParentId = 2 },
                    new DataItem () { Text = "Item 2.2", Id = 9, ParentId = 2 },
                    new DataItem () { Text = "Item 2.3", Id = 10, ParentId = 2 },
                    new DataItem () { Text = "Item 3.1", Id = 11, ParentId = 3 },
                    new DataItem () { Text = "Item 3.2", Id = 12, ParentId = 3 },
                    new DataItem () { Text = "Item 3.3", Id = 13, ParentId = 3, }
            };

            foreach (var item in source)
            {
                item.SetOwnerCollection(source);
            }

            this.DataContext = source;
        }
        // << radtreeview-how-to-bind-to-self-referencing-data-block_10-cs

    }
}