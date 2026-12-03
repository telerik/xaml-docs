using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class RowDetailsTemplateselector : Window
    {
        public RowDetailsTemplateselector()
        {
            this.InitializeComponent();
        }       
    }

    // >> radgridview-row-details-templateselector-example_1_custom_implementation_of_a_datatemplateselector-cs
    public class MyCustomRowDetailsTemplateSelector : DataTemplateSelector
    {
        public override System.Windows.DataTemplate SelectTemplate(object item, System.Windows.DependencyObject container)
        {
            if (item is Club)
            {
                Club club = item as Club;
                if (club.StadiumCapacity > 50000)
                {
                    return BigStadium;
                }
                else
                {
                    return SmallStadium;
                }
            }
            return null;
        }
        public DataTemplate BigStadium { get; set; }
        public DataTemplate SmallStadium { get; set; }
    }
    // << radgridview-row-details-templateselector-example_1_custom_implementation_of_a_datatemplateselector-cs
}