using System.Windows;
using System.Windows.Media;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Slider
{
    public partial class FeaturesTickMarksTicksAndTickFrequency : Window
    {
        public FeaturesTickMarksTicksAndTickFrequency()
        {
            this.InitializeComponent();
            // >> radslider-features-tick-marks-ticks-and-tick-frequency-block_2-cs
            RadSlider radSlider1 = new RadSlider();
            radSlider1.Maximum = 10;
            DoubleCollection tickCollection = new DoubleCollection();
            tickCollection.Add(3);
            tickCollection.Add(5);
            tickCollection.Add(7);
            radSlider1.Ticks = tickCollection;
            radSlider1.TickPlacement = TickPlacement.TopLeft;
            LayoutRoot.Children.Add(radSlider1);
            // << radslider-features-tick-marks-ticks-and-tick-frequency-block_2-cs
        }



    }
}