using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.ContextMenu
{
    public partial class HowToSelectTheClickedItemOfRadtreeview : Window
    {
        public HowToSelectTheClickedItemOfRadtreeview()
        {
            this.InitializeComponent();
        }

        // >> radcontextmenu-how-to-select-the-clicked-item-of-radtreeview-block_3-cs
        private void RadContextMenu_Opened3(object sender, RoutedEventArgs e)
        {
        }
        // << radcontextmenu-how-to-select-the-clicked-item-of-radtreeview-block_3-cs

        // >> radcontextmenu-how-to-select-the-clicked-item-of-radtreeview-block_4-cs
        private void RadContextMenu_Opened4(object sender, RoutedEventArgs e)
        {
            RadTreeViewItem item = this.radContextMenu.GetClickedElement<RadTreeViewItem>();
        }
        // << radcontextmenu-how-to-select-the-clicked-item-of-radtreeview-block_4-cs

        // >> radcontextmenu-how-to-select-the-clicked-item-of-radtreeview-block_5-cs
        private void RadContextMenu_Opened(object sender, RoutedEventArgs e)
        {
            RadTreeViewItem item = this.radContextMenu.GetClickedElement<RadTreeViewItem>();
            if (item != null)
            {
                this.radTreeView.SelectedItem = item;
            }
        }
        // << radcontextmenu-how-to-select-the-clicked-item-of-radtreeview-block_5-cs
    }
}