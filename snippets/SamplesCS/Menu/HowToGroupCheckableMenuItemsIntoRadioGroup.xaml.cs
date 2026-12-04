using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.Menu
{
    public partial class HowToGroupCheckableMenuItemsIntoRadioGroup : Window
    {
        public HowToGroupCheckableMenuItemsIntoRadioGroup()
        {
            this.InitializeComponent();
        }

        // >> radmenu-how-to-group-checkable-menu-items-into-radio-group-block_3-cs
        private void radMenu_ItemClick(object sender, RadRoutedEventArgs e)
        {
            var currentItem = e.OriginalSource as RadMenuItem;
            if (currentItem.IsCheckable && currentItem.Tag != null)
            {
                //the place for the radio items logic
            }
        }
        // << radmenu-how-to-group-checkable-menu-items-into-radio-group-block_3-cs

        // >> radmenu-how-to-group-checkable-menu-items-into-radio-group-block_4-cs
        private List<RadMenuItem> GetSiblingGroupItems(RadMenuItem currentItem)
        {
            var parentItem = currentItem.ParentOfType<RadMenuItem>();
            if (parentItem == null)
            {
                return null;
            }
            List<RadMenuItem> items = new List<RadMenuItem>();
            foreach (var item in parentItem.Items)
            {
                RadMenuItem container = parentItem.ItemContainerGenerator.ContainerFromItem(item) as RadMenuItem;
                if (container == null || container.Tag == null)
                {
                    continue;
                }
                if (container.Tag.Equals(currentItem.Tag))
                {
                    items.Add(container);
                }
            }
            return items;
        }
        // << radmenu-how-to-group-checkable-menu-items-into-radio-group-block_4-cs

        // >> radmenu-how-to-group-checkable-menu-items-into-radio-group-block_5-cs
        private void radMenu_ItemClick2(object sender, Telerik.Windows.RadRoutedEventArgs e)
        {
            var currentItem = e.OriginalSource as RadMenuItem;
            if (currentItem.IsCheckable && currentItem.Tag != null)
            {
                var siblingItems = this.GetSiblingGroupItems(currentItem);
                if (siblingItems != null)
                {
                    foreach (var item in siblingItems)
                    {
                        if (item != currentItem)
                        {
                            item.IsChecked = false;
                        }
                    }
                }
            }
        }
        // << radmenu-how-to-group-checkable-menu-items-into-radio-group-block_5-cs

        // >> radmenu-how-to-group-checkable-menu-items-into-radio-group-block_6-cs
        public class MenuItem
        {
            public string Header { get; set; }
            public bool IsCheckable { get; set; }
            public string RadioGroup { get; set; }
            public bool IsSeparator { get; set; }
            public ObservableCollection<MenuItem> SubMenuItems { get; set; }
        }
        // << radmenu-how-to-group-checkable-menu-items-into-radio-group-block_6-cs

        // >> radmenu-how-to-group-checkable-menu-items-into-radio-group-block_8-cs
        public class ViewModel
        {
            public ObservableCollection<MenuItem> MenuItems { get; set; }

            public ViewModel()
            {
                this.MenuItems = new ObservableCollection<MenuItem>
        {
            new MenuItem { Header = "File", SubMenuItems = new ObservableCollection<MenuItem>
            {
                new MenuItem { Header = "Exit", IsCheckable = true, RadioGroup = "1" },
            }},
            new MenuItem { Header = "Options", SubMenuItems = new ObservableCollection<MenuItem>
            {
                new MenuItem { Header = "Radio Button 1.1", IsCheckable = true, RadioGroup = "1" },
                new MenuItem { Header = "Radio Button 1.2", IsCheckable = true, RadioGroup = "1" },
                new MenuItem { Header = "Radio Button 1.3", IsCheckable = true, RadioGroup = "1" },
                new MenuItem { IsSeparator = true },
                new MenuItem { Header = "Radio Button 2.1", IsCheckable = true, RadioGroup = "2" },
                new MenuItem { Header = "Radio Button 2.2", IsCheckable = true, RadioGroup = "2" },
                new MenuItem { Header = "Radio Button 2.3", IsCheckable = true, RadioGroup = "2" },
            }},
        };
            }
        }
        // << radmenu-how-to-group-checkable-menu-items-into-radio-group-block_8-cs

    }
}