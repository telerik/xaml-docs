using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls.Data.PropertyGrid;

namespace WpfApplication.SamplesCS.PropertyGrid
{
    public partial class StylesAndTemplatesGroupStyleSelectors : Window
    {
        public StylesAndTemplatesGroupStyleSelectors()
        {
            this.InitializeComponent();
        }
    }

    // >> radpropertygrid-styles-and-templates-group-style-selectors-block_1-cs
    public class GroupStyleSelector : StyleSelector
    {
        public override Style SelectStyle(object item, DependencyObject container)
        {
            GroupDefinition groupDef = item as GroupDefinition;
            if (groupDef.DisplayName == "Group Name")
            {
                return this.NameGroupStyle;
            }
            else if (groupDef.DisplayName == "Group Phone")
            {
                return this.PhoneGroupStyle;
            }
            else
            {
                return this.TitleGroupStyle;
            }
        }
        public Style NameGroupStyle { get; set; }
        public Style PhoneGroupStyle { get; set; }
        public Style TitleGroupStyle { get; set; }
    }
    // << radpropertygrid-styles-and-templates-group-style-selectors-block_1-cs
}