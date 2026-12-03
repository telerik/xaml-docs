using System.Windows;
using Telerik.Charting;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Map
{
    public partial class HowToDisposingMap : Window
    {
        public HowToDisposingMap()
        {
            this.InitializeComponent();
            RadMap radMap = new RadMap();
            // >> radmap-how-to-disposing-map-block_1-cs
            radMap.Dispose();
            // << radmap-how-to-disposing-map-block_1-cs
        }



    }
}