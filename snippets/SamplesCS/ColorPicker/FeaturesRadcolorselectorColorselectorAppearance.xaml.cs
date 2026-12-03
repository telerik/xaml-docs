using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.ColorPicker
{
    public partial class FeaturesRadcolorselectorColorselectorAppearance : Window
    {
        public FeaturesRadcolorselectorColorselectorAppearance()
        {
            this.InitializeComponent();
        }

        private void SetNoColorVisibility()
        {
            // >> radcolorpicker-features-radcolorselector-colorselector-appearance-block_2-cs
            RadColorSelector selector = new RadColorSelector();
            selector.NoColorVisibility = Visibility.Visible;
            // selector.NoColorVisibility= Visibility.Collapsed;
            // << radcolorpicker-features-radcolorselector-colorselector-appearance-block_2-cs
        }

        private void SetStandardPaletteVisibility()
        {
            // >> radcolorpicker-features-radcolorselector-colorselector-appearance-block_4-cs
            RadColorSelector selector = new RadColorSelector();
            selector.StandardPaletteVisibility = Visibility.Visible;
            // selector.StandardPaletteVisibility = Visibility.Collapsed;
            // << radcolorpicker-features-radcolorselector-colorselector-appearance-block_4-cs
        }

        private void SetHeaderPaletteVisibility()
        {
            // >> radcolorpicker-features-radcolorselector-colorselector-appearance-block_6-cs
            RadColorSelector selector = new RadColorSelector();
            selector.HeaderPaletteVisibility = Visibility.Visible;
            // selector.HeaderPaletteVisibility = Visibility.Collapsed;
            // << radcolorpicker-features-radcolorselector-colorselector-appearance-block_6-cs
        }

        private void SetStandardPaletteHeaderText()
        {
            // >> radcolorpicker-features-radcolorselector-colorselector-appearance-block_8-cs
            RadColorSelector selector = new RadColorSelector();
            selector.StandardPaletteHeaderText = "header";
            // << radcolorpicker-features-radcolorselector-colorselector-appearance-block_8-cs
        }

        private void SetMainPaletteHeaderText()
        {
            // >> radcolorpicker-features-radcolorselector-colorselector-appearance-block_10-cs
            RadColorSelector selector = new RadColorSelector();
            selector.MainPaletteHeaderText = "header";
            // << radcolorpicker-features-radcolorselector-colorselector-appearance-block_10-cs
        }

        private void SetNoColorText()
        {
            // >> radcolorpicker-features-radcolorselector-colorselector-appearance-block_12-cs
            RadColorSelector selector = new RadColorSelector();
            selector.NoColorText = "No Color Text";
            // << radcolorpicker-features-radcolorselector-colorselector-appearance-block_12-cs
        }
    }
}