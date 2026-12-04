using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using WpfApplication.SamplesCS.Chat;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class TemplateSelectorsCellTemplateSelector : Window
    {
        public TemplateSelectorsCellTemplateSelector()
        {
            this.InitializeComponent();
        }        
    }

    // >> radgridview-template-selectors-cell-template-selector-block_1-cs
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
    // << radgridview-template-selectors-cell-template-selector-block_1-cs
}