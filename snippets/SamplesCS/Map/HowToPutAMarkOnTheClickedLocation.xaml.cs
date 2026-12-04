using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Map;

namespace WpfApplication.SamplesCS.Map
{
    public partial class HowToPutAMarkOnTheClickedLocation : Window
    {
        public HowToPutAMarkOnTheClickedLocation()
        {
            this.InitializeComponent();
        }

        // >> radmap-how-to-put-a-mark-on-the-clicked-location-block_2-cs
        private void radMap_MapMouseClick(object sender, MapMouseRoutedEventArgs eventArgs)
        {
            this.informationLayer.Items.Clear();
            this.informationLayer.Items.Add(eventArgs.Location);
        }
        // << radmap-how-to-put-a-mark-on-the-clicked-location-block_2-cs

    }
}