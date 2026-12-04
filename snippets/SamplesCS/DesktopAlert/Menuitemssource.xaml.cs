using Telerik.Windows.Controls;
using System.Collections.ObjectModel;
using System.Windows;

namespace WpfApplication.SamplesCS.DesktopAlert
{
    public partial class Menuitemssource : Window
    {
        public Menuitemssource()
        {
            this.InitializeComponent();
        }

        // >> raddesktopalert-menuitemssource-preparing_the_data-cs
        public static ObservableCollection<DesktopAlertMenuItem> GetDesktopAlertMenuItems()
        {
            ObservableCollection<DesktopAlertMenuItem> items = new ObservableCollection<DesktopAlertMenuItem>();
            DesktopAlertMenuItem copyItem = new DesktopAlertMenuItem()
            {
                Header = "Copy",
            };
            items.Add(copyItem);
            DesktopAlertMenuItem pasteItem = new DesktopAlertMenuItem()
            {
                Header = "Paste",
            };
            items.Add(pasteItem);
            DesktopAlertMenuItem separatorItem = new DesktopAlertMenuItem()
            {
                IsSeparator = true
            };
            items.Add(separatorItem);
            DesktopAlertMenuItem cutItem = new DesktopAlertMenuItem()
            {
                Header = "Cut",
            };
            items.Add(cutItem);
            return items;
        }
        // << raddesktopalert-menuitemssource-preparing_the_data-cs

        void SetMenuItemsSource()
        {
            RadDesktopAlert alert = new RadDesktopAlert();
            // >> raddesktopalert-menuitemssource-setting_menuitemssource-cs
            alert.MenuItemsSource = GetDesktopAlertMenuItems();
            // << raddesktopalert-menuitemssource-setting_menuitemssource-cs
        }

        void SetMenuItemContainerStyle()
        {
            // >> raddesktopalert-menuitemssource-setting_menuitemcontainerstyle-cs
            var alert = new RadDesktopAlert();
            alert.ShowMenuButton = true;
            alert.MenuItemsSource = GetDesktopAlertMenuItems();
            alert.MenuItemContainerStyle = this.Resources["DesktopAlertMenuItemContainerStyle"] as Style;
            // << raddesktopalert-menuitemssource-setting_menuitemcontainerstyle-cs
        }
    }
}