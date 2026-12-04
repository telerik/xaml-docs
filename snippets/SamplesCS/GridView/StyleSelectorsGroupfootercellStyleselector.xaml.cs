using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Data;
using Telerik.Windows.Controls.GridView;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class StyleSelectorsGroupfootercellStyleselector : Window
    {
        public StyleSelectorsGroupfootercellStyleselector()
        {
            this.InitializeComponent();
        }        
    }

    // >> radgridview-style-selectors-groupfootercell-styleselector-example_1_the_groupfootercellstyleselector_class-cs
    public class GroupFooterCellStyleSelector : StyleSelector
    {
        public override Style SelectStyle(object item, DependencyObject container)
        {
            var cell = container as GridViewGroupFooterCell;
            var footerRow = cell.ParentRow as GridViewGroupFooterRow;
            var group = footerRow.Group as QueryableCollectionViewGroup;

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
    // << radgridview-style-selectors-groupfootercell-styleselector-example_1_the_groupfootercellstyleselector_class-cs

}