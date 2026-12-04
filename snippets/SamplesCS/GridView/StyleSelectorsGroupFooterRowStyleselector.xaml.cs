using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Data;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class StyleSelectorsGroupFooterRowStyleselector : Window
    {
        public StyleSelectorsGroupFooterRowStyleselector()
        {
            this.InitializeComponent();
        }        
    }

    // >> radgridview-style-selectors-group-footer-row-styleselector-example_1_the_groupfooterrowstyleselector_class-cs
    public class GroupFooterRowStyleSelector : StyleSelector
    {
        public override Style SelectStyle(object item, DependencyObject container)
        {
            var group = item as QueryableCollectionViewGroup;

            if (group != null)
            {
                if (group.ItemCount > 1)
                {
                    return BigGroupStyle;
                }
                else
                {
                    return SmallGroupStyle;
                }
            }

            return null;
        }

        public Style BigGroupStyle { get; set; }
        public Style SmallGroupStyle { get; set; }
    }
    // << radgridview-style-selectors-group-footer-row-styleselector-example_1_the_groupfooterrowstyleselector_class-cs
}