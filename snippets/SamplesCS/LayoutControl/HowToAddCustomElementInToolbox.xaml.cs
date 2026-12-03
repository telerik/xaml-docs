using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls.LayoutControl;

namespace WpfApplication.SamplesCS.LayoutControl
{
    public partial class HowToAddCustomElementInToolbox : Window
    {
        public HowToAddCustomElementInToolbox()
        {
            this.InitializeComponent();
        }


        public void AddCustomElements()
        {
            // >> radlayoutcontrol-how-to-add-custom-element-in-toolbox-example_2_creat_item_proxies_and_add_them_in_the_newitems_collection-cs
            LayoutControlHierarchicalNodeProxy buttonToolBoxProxy = new LayoutControlHierarchicalNodeProxy();
            buttonToolBoxProxy.Header = "Button";
            buttonToolBoxProxy.OriginalItemType = typeof(Button);
            buttonToolBoxProxy.OriginalItem = new Button() { Content = "Button" };

            LayoutControlHierarchicalNodeProxy textBoxToolBoxProxy = new LayoutControlHierarchicalNodeProxy();
            textBoxToolBoxProxy.Header = "TextBox";
            textBoxToolBoxProxy.OriginalItemType = typeof(TextBox);
            textBoxToolBoxProxy.OriginalItem = new TextBox() { Text = "Your input.." };

            this.toolBoxView.NewItems.Add(buttonToolBoxProxy);
            this.toolBoxView.NewItems.Add(textBoxToolBoxProxy);
            // << radlayoutcontrol-how-to-add-custom-element-in-toolbox-example_2_creat_item_proxies_and_add_them_in_the_newitems_collection-cs
        }
    }
}