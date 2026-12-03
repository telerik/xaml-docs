using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class StyleSelectorsRowdetailsStyleselector : Window
    {
        public StyleSelectorsRowdetailsStyleselector()
        {
            this.InitializeComponent();
        }        
    }

    // >> radgridview-style-selectors-rowdetails-styleselector-example_1_the_conditionalstyleselector_class-cs
    public class ConditionalStyleSelector : StyleSelector
    {
        public override Style SelectStyle(object item, DependencyObject container)
        {
            if (item is Club)
            {
                var club = item as Club;
                if (club.StadiumCapacity > 50000)
                {
                    return BigStadiumStyle;
                }
                else
                {
                    return SmallStadiumStyle;
                }
            }

            return base.SelectStyle(item, container);
        }

        public Style BigStadiumStyle { get; set; }
        public Style SmallStadiumStyle { get; set; }
    }
    // << radgridview-style-selectors-rowdetails-styleselector-example_1_the_conditionalstyleselector_class-cs
}