using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class StyleSelectorsCellStyleSelector : Window
    {
        public StyleSelectorsCellStyleSelector()
        {
            this.InitializeComponent();
        }

        // >> radgridview-style-selectors-cell-style-selector-example_1_the_stadiumcapacitystyle_class-cs
        public class StadiumCapacityStyle : StyleSelector
        {
            public override Style SelectStyle(object item, DependencyObject container)
            {
                if (item is Club)
                {
                    Club club = item as Club;
                    if (club.StadiumCapacity > 50000)
                    {
                        return BigStadiumStyle;
                    }
                    else
                    {
                        return SmallStadiumStyle;
                    }
                }
                return null;
            }
            public Style BigStadiumStyle { get; set; }
            public Style SmallStadiumStyle { get; set; }
        }
        // << radgridview-style-selectors-cell-style-selector-example_1_the_stadiumcapacitystyle_class-cs
    }
}