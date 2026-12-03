using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Map;
using System.Linq;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesInformationLayerColorizer : Window
    {
        public FeaturesInformationLayerColorizer()
        {
            this.InitializeComponent();
        }

        // >> radmap-features-information-layer-colorizer-block_9-cs
        private void ColorMeasureScale_PrepareCompleted(object sender, Telerik.Windows.Controls.Map.ShapeColorizerEventArgs e)
        {
            ColorMeasureScale scale = sender as ColorMeasureScale;
            if (scale != null)
            {
                //this lines of code modify the second last item and remove the last item.
                scale.RangeCollection[scale.RangeCollection.Count - 2].MaxValue = scale.RangeCollection.Last().MaxValue;
                scale.RangeCollection.Remove(scale.RangeCollection.Last());
            }
        }
        // << radmap-features-information-layer-colorizer-block_9-cs

    }
}