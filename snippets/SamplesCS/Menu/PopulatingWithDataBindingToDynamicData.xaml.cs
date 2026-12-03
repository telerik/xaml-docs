using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using System;

namespace WpfApplication.SamplesCS.Menu
{
    public partial class PopulatingWithDataBindingToDynamicData : Window
    {
        public PopulatingWithDataBindingToDynamicData()
        {
            this.InitializeComponent();
        }

        // >> radmenu-populating-with-data-binding-to-dynamic-data-block_1-cs
        public class MenuItem
        {
            public MenuItem()
            {
                this.SubItems = new ObservableCollection<MenuItem>();
            }
            public string Text
            {
                get;
                set;
            }
            public Uri IconUrl
            {
                get;
                set;
            }
            public ObservableCollection<MenuItem> SubItems
            {
                get;
                set;
            }
        }
        // << radmenu-populating-with-data-binding-to-dynamic-data-block_1-cs

        // >> radmenu-populating-with-data-binding-to-dynamic-data-block_3-cs
        public ObservableCollection<MenuItem> GetMenuItems()
        {
            ObservableCollection<MenuItem> items = new ObservableCollection<MenuItem>();
            ObservableCollection<MenuItem> fileSubItems = new ObservableCollection<MenuItem>();
            MenuItem newItem = new MenuItem()
            {
                IconUrl = new Uri("/Images/newFile.png", UriKind.Relative),
                Text = "New File"
            };
            fileSubItems.Add(newItem);
            MenuItem openItem = new MenuItem()
            {
                IconUrl = new Uri("/Images/open.png", UriKind.Relative),
                Text = "Open File"
            };
            fileSubItems.Add(openItem);
            MenuItem saveItem = new MenuItem()
            {
                IconUrl = new Uri("/Images/save.png", UriKind.Relative),
                Text = "Save File"
            };
            fileSubItems.Add(saveItem);
            MenuItem fileItem = new MenuItem()
            {
                SubItems = fileSubItems,
                Text = "File"
            };
            items.Add(fileItem);
            MenuItem editItem = new MenuItem()
            {
                Text = "Edit"
            };
            items.Add(editItem);
            MenuItem viewItem = new MenuItem()
            {
                Text = "View"
            };
            items.Add(viewItem);
            return items;
        }
        // << radmenu-populating-with-data-binding-to-dynamic-data-block_3-cs


        // >> radmenu-populating-with-data-binding-to-dynamic-data-block_5-cs
        public void SetDataSource()
        {
            this.radMenu.ItemsSource = this.GetMenuItems();
        }
        // << radmenu-populating-with-data-binding-to-dynamic-data-block_5-cs

    }
}