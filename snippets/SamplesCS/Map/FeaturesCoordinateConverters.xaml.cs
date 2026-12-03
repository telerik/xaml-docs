using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Map;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesCoordinateConverters : Window
    {
        public FeaturesCoordinateConverters()
        {
            this.InitializeComponent();
        }


    }
    // >> radmap-features-coordinate_converters-block_2-cs
    public class CustomCoordinateConverter : ICoordinateConverter
    {
        public LocationCollection ConvertBack(LocationCollection collection)
        {
            return new LocationCollection();
        }

        public LocationCollection ConvertTo(LocationCollection collection)
        {
            return new LocationCollection();
        }

        public Location FromLocation(Location location)
        {
            return new Location();
        }

        public Location ToLocation(object coordinates)
        {
            return new Location();
        }

        public string ToString(Location location)
        {
            return location.ToString();
        }
    }
    // << radmap-features-coordinate_converters-block_2-cs

}