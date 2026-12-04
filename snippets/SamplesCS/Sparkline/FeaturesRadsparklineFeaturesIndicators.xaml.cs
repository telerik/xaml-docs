using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Sparkline
{
    public partial class FeaturesRadsparklineFeaturesIndicators : Window
    {
        public FeaturesRadsparklineFeaturesIndicators()
        {
            this.InitializeComponent();
            // >> radsparkline-features-radsparkline-features-indicators-block_2-cs
            this.sparklineControl.ShowMarkers = true;
            // << radsparkline-features-radsparkline-features-indicators-block_2-cs

            // >> radsparkline-features-radsparkline-features-indicators-block_5-cs
            this.sparklineControl.ShowHighPointIndicators = true;
            // << radsparkline-features-radsparkline-features-indicators-block_5-cs

            // >> radsparkline-features-radsparkline-features-indicators-block_8-cs
            this.sparklineControl.ShowLowPointIndicators = true;
            // << radsparkline-features-radsparkline-features-indicators-block_8-cs

            // >> radsparkline-features-radsparkline-features-indicators-block_11-cs
            this.sparklineControl.ShowNegativePointIndicators = true;
            // << radsparkline-features-radsparkline-features-indicators-block_11-cs

            // >> radsparkline-features-radsparkline-features-indicators-block_14-cs
            this.sparklineControl.ShowFirstPointIndicator = true;
            // << radsparkline-features-radsparkline-features-indicators-block_14-cs

            // >> radsparkline-features-radsparkline-features-indicators-block_17-cs
            this.sparklineControl.ShowLastPointIndicator = true;
            // << radsparkline-features-radsparkline-features-indicators-block_17-cs
        }



    }
}