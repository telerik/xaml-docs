using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Map;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesWraparound : Window
    {
        RadMap myRadMap;
        private Location standardLocation;

        public FeaturesWraparound()
        {
            this.InitializeComponent();
            // >> radmap-features-wraparound-block_2-cs
            Location shiftedLocation = this.myRadMap.GetShiftedLocation(standardLocation);
            // << radmap-features-wraparound-block_2-cs

            // >> radmap-features-wraparound-block_3-cs
            Location desiredLocation = this.myRadMap.GetCoercedLocation(shiftedLocation);
            // << radmap-features-wraparound-block_3-cs
        }



    }
}