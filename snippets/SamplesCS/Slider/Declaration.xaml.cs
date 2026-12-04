using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Slider
{
    public partial class Declaration : Window
    {
        public Declaration()
        {
            this.InitializeComponent();
            // >> radslider-declaration-block_2-cs
            RadSlider slider = new RadSlider();
            slider.Maximum = 100;
            slider.Minimum = 0;
            slider.Value = 5;
            slider.SmallChange = 1;
            // << radslider-declaration-block_2-cs
        }



    }
}