using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Data;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class StyleSelectorsGroupRowStyleSelector : Window
    {
        public StyleSelectorsGroupRowStyleSelector()
        {
            this.InitializeComponent();
        }        
    }

    // >> radgridview-style-selectors-group-row-style-selector-example_1_the_grouprowstyleselector_class-cs
    public class GroupRowStyleSelector : StyleSelector
    {
        public override Style SelectStyle(object item, DependencyObject container)
        {
            var group = item as QueryableCollectionViewGroup;
            if (group.ItemCount > 1)
            {
                return BigGroupStyle;
            }
            else
            {
                return SmallGroupStyle;
            }
        }

        public Style BigGroupStyle { get; set; }
        public Style SmallGroupStyle { get; set; }
    }
    // << radgridview-style-selectors-group-row-style-selector-example_1_the_grouprowstyleselector_class-cs
}