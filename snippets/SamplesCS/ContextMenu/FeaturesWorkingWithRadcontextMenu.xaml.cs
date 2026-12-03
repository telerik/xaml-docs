using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.ContextMenu
{
    public partial class FeaturesWorkingWithRadcontextMenu : Window
    {
        private RadContextMenu radContextMenu;

        public FeaturesWorkingWithRadcontextMenu()
        {
            this.InitializeComponent();
        }

        private void AttachContextMenu()
        {
            // >> radcontextmenu-features-working-with-radcontext-menu-example_1_attach_a_radcontextmenu-cs
            RadContextMenu radContextMenu = new RadContextMenu();
            RadContextMenu.SetContextMenu(this.textBox, radContextMenu);
            // << radcontextmenu-features-working-with-radcontext-menu-example_1_attach_a_radcontextmenu-cs
        }

        private void AddMenuItems()
        {
            // >> radcontextmenu-features-working-with-radcontext-menu-example_2_add_menu_items-cs
            RadContextMenu radContextMenu = new RadContextMenu();
            RadMenuItem copyItem = new RadMenuItem();
            copyItem.Header = "Copy";
            radContextMenu.Items.Add(copyItem);
            RadMenuItem pasteItem = new RadMenuItem();
            pasteItem.Header = "Paste";
            radContextMenu.Items.Add(pasteItem);
            RadMenuItem cutItem = new RadMenuItem();
            cutItem.Header = "Cut";
            radContextMenu.Items.Add(cutItem);
            RadContextMenu.SetContextMenu(this.textBox, radContextMenu);
            // << radcontextmenu-features-working-with-radcontext-menu-example_2_add_menu_items-cs
        }

        private void GetClickedElement()
        {
            // >> radcontextmenu-features-working-with-radcontext-menu-example_3_get_clicked_element-cs
            RadTreeViewItem item = radContextMenu.GetClickedElement<RadTreeViewItem>();
            // << radcontextmenu-features-working-with-radcontext-menu-example_3_get_clicked_element-cs
        }
    }
}