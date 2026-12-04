using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Map;

namespace WpfApplication.SamplesCS.Map
{
    public partial class HowToBringALocationIntoView : Window
    {
        public HowToBringALocationIntoView()
        {
            this.InitializeComponent();
        }

        // >> radmap-how-to-bring-a-location-into-view-block_2-cs
        private void BringLocationIntoView(Location desiredLocation)
        {
            this.radMap.Center = desiredLocation;
        }
        // << radmap-how-to-bring-a-location-into-view-block_2-cs

    }
}