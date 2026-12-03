using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.MultiColumnComboBox
{
    public partial class SelectionboxStylesAndTemplates : Window
    {
        public SelectionboxStylesAndTemplates()
        {
            this.InitializeComponent();
        }
    }

    // >> radmulticolumncombobox-selectionbox-styles-and-templates-block_2-cs
    public class MySelectionBoxStyleSelector : StyleSelector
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
    // << radmulticolumncombobox-selectionbox-styles-and-templates-block_2-cs

    // >> radmulticolumncombobox-selectionbox-styles-and-templates-block_5-cs
    public class MyCellTemplateSelector : DataTemplateSelector
    {
        public override System.Windows.DataTemplate SelectTemplate(object item, System.Windows.DependencyObject container)
        {
            if (item is Club)
            {
                Club club = item as Club;
                if (club.StadiumCapacity > 50000)
                {
                    return bigStadium;
                }
                else
                {
                    return smallStadium;
                }
            }
            return null;
        }
        public DataTemplate bigStadium { get; set; }
        public DataTemplate smallStadium { get; set; }
    }
    // << radmulticolumncombobox-selectionbox-styles-and-templates-block_5-cs

    class Club
    {
        public int StadiumCapacity { get; set; }
    }

}