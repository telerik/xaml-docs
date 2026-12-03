using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.GridView;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class StyleSelectorsMergedCellsStyleSelector : Window
    {
        public StyleSelectorsMergedCellsStyleSelector()
        {
            this.InitializeComponent();
        }        
    }

    // >> radgridview-style-selectors-merged-cells-style-selector-example_1_the_stadiumcapacitystyleselector_class-cs
    public class StadiumCapacityStyleSelector : StyleSelector
    {
        public override Style SelectStyle(object item, DependencyObject container)
        {
            var cell = item as MergedCellInfo;

            if (cell != null)
            {
                if (int.Parse(cell.Value.ToString()) > 50000)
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
    // << radgridview-style-selectors-merged-cells-style-selector-example_1_the_stadiumcapacitystyleselector_class-cs
}