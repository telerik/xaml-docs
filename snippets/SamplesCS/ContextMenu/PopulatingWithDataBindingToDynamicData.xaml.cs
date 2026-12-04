using Telerik.Windows.Controls;
using System;
using System.Windows;
using System.Windows.Input;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.ContextMenu
{
    public partial class PopulatingWithDataBindingToDynamicData : Window
    {
        public PopulatingWithDataBindingToDynamicData()
        {
            this.InitializeComponent();
        }

        // >> radcontextmenu-populating-with-data-binding-to-dynamic-data-example_1_the_menuitem_class-cs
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
            public bool IsSeparator
            {
                get;
                set;
            }
            public ICommand Command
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
        // << radcontextmenu-populating-with-data-binding-to-dynamic-data-example_1_the_menuitem_class-cs

        // >> radcontextmenu-populating-with-data-binding-to-dynamic-data-example_2_generating_menu_items-cs
        public ObservableCollection<MenuItem> GetMenuItems()
        {
            ObservableCollection<MenuItem> items = new ObservableCollection<MenuItem>();
            MenuItem copyItem = new MenuItem()
            {
                IconUrl = new Uri("Images/copy.png", UriKind.Relative),
                Text = "Copy",
            };
            items.Add(copyItem);
            MenuItem pasteItem = new MenuItem()
            {
                IconUrl = new Uri("Images/paste.png", UriKind.Relative),
                Text = "Paste",
            };
            items.Add(pasteItem);
            MenuItem cutItem = new MenuItem()
            {
                IconUrl = new Uri("Images/cut.png", UriKind.Relative),
                Text = "Cut",
            };
            items.Add(cutItem);
            MenuItem separatorItem = new MenuItem()
            {
                IsSeparator = true
            };
            items.Add(separatorItem);
            MenuItem selectAllItem = new MenuItem()
            {
                Text = "Select All"
            };
            items.Add(selectAllItem);

            return items;
        }
        // << radcontextmenu-populating-with-data-binding-to-dynamic-data-example_2_generating_menu_items-cs
        RadContextMenu radContextMenu;
        private void SetItemsSource()
        {

            // >> radcontextmenu-populating-with-data-binding-to-dynamic-data-example_3_setting_radcontextmenu_s_itemssource-cs
            this.radContextMenu.ItemsSource = this.GetMenuItems();
            // << radcontextmenu-populating-with-data-binding-to-dynamic-data-example_3_setting_radcontextmenu_s_itemssource-cs
        }
    }
}