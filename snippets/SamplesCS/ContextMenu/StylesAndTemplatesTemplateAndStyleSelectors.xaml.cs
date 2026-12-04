using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.ContextMenu
{
    public partial class StylesAndTemplatesTemplateAndStyleSelectors : Window
    {
        public StylesAndTemplatesTemplateAndStyleSelectors()
        {
            this.InitializeComponent();
        }
    }

    public class MenuItem
    {
        public string Text { get; set; }
    }

    // >> radcontextmenu-styles-and-templates-template-and-style-selectors-define_the_itemtemplateselector-cs
    public class MyTemplateSelector : DataTemplateSelector
    {
        public DataTemplate CutTemplate { get; set; }
        public DataTemplate DefaultTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if (item.ToString() == "Cut")
            {
                return this.CutTemplate;
            }
            return this.DefaultTemplate;
        }
    }
    // << radcontextmenu-styles-and-templates-template-and-style-selectors-define_the_itemtemplateselector-cs

    // >> radcontextmenu-styles-and-templates-template-and-style-selectors-example_3_define_the_itemcontainerstyleselector-cs
    public class MyStyleSelector : StyleSelector
    {
        public Style CutStyle { get; set; }
        public Style DefaultStyle { get; set; }

        public override Style SelectStyle(object item, DependencyObject container)
        {
            var menuItem = item as MenuItem;
            if (menuItem.Text == "Cut")
            {
                return this.CutStyle;
            }
            return this.DefaultStyle;
        }
    }
    // << radcontextmenu-styles-and-templates-template-and-style-selectors-example_3_define_the_itemcontainerstyleselector-cs
}