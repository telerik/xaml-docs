using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.TileList
{
    public partial class FeaturesItemtemplateselector : Window
    {
        public FeaturesItemtemplateselector()
        {
            this.InitializeComponent();
        }



    }
    // >> radtilelist-features-itemtemplateselector-block_1-cs
    public class MyTileTemplateSelector : DataTemplateSelector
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
    // << radtilelist-features-itemtemplateselector-block_1-cs
    class Club
    {
        public string Name { get; set; }
        public int StadiumCapacity { get; set; }
    }
}