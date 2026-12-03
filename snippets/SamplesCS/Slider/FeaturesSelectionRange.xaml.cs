using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Slider
{
    public partial class FeaturesSelectionRange : Window
    {
        public FeaturesSelectionRange()
        {
            this.InitializeComponent();
            // >> radslider-features-selection-range-block_3-cs
            slider.Selection = new SelectionRange<double>(0.2, 0.4);
            // << radslider-features-selection-range-block_3-cs

            // >> radslider-features-selection-range-block_6-cs
            slider.MinimumRangeSpan = 5;
            slider.MaximumRangeSpan = 30;
            // << radslider-features-selection-range-block_6-cs

            // >> radslider-features-selection-range-block_9-cs
            slider.IsCoercionSuppressed = true;
            // << radslider-features-selection-range-block_9-cs
        }



    }
}