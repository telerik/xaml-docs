using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Map;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesClickModes : Window
    {
        public FeaturesClickModes()
        {
            this.InitializeComponent();
        }

        // >> radmap-features-click-modes-block_3-cs
        private void radMap_MapMouseClick(object sender, MapMouseRoutedEventArgs e)
        {
            //implement logic regarding single click here
        }
        private void radMap_MapMouseDoubleClick(object sender, MapMouseRoutedEventArgs e)
        {
            //implement logic regarding double click here
        }
        // << radmap-features-click-modes-block_3-cs

    }
}