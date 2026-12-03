using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Windows.Media;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.ColorPicker
{
    public partial class FeaturesRadcolorselectorColorselectorPopulating : Window
    {
        public FeaturesRadcolorselectorColorselectorPopulating()
        {
            this.InitializeComponent();
        }

        private void SetSelectedColor()
        {
            // >> radcolorpicker-features-radcolorselector-colorselector-populating-block_2-cs
            RadColorSelector colorSelector = new RadColorSelector();
            colorSelector.SelectedColor = Colors.Red;
            // << radcolorpicker-features-radcolorselector-colorselector-populating-block_2-cs

            // >> radcolorpicker-features-radcolorselector-colorselector-populating-block_3-cs
            colorSelector.SelectedColorChanged += new EventHandler(colorSelector_SelectedColorChanged);

            void colorSelector_SelectedColorChanged(object sender, EventArgs e)
            {
                RadColorSelector selector = sender as RadColorSelector;
                Color selectedColor = selector.SelectedColor;
            }
            // << radcolorpicker-features-radcolorselector-colorselector-populating-block_3-cs
        }

        private void SetMainPalette()
        {
            // >> radcolorpicker-features-radcolorselector-colorselector-populating-block_5-cs
            RadColorSelector colorSelector = new RadColorSelector();
            colorSelector.MainPalette = ColorPreset.Grayscale;
            // << radcolorpicker-features-radcolorselector-colorselector-populating-block_5-cs
        }

        private void SetHeaderPalette()
        {
            // >> radcolorpicker-features-radcolorselector-colorselector-populating-block_7-cs
            RadColorSelector colorSelector = new RadColorSelector();
            colorSelector.HeaderPalette = ColorPreset.Office;
            // << radcolorpicker-features-radcolorselector-colorselector-populating-block_7-cs
        }

        private void SetStandardPalette()
        {
            // >> radcolorpicker-features-radcolorselector-colorselector-populating-block_9-cs
            RadColorSelector colorSelector = new RadColorSelector();
            colorSelector.StandardPalette = ColorPreset.Standard;
            // << radcolorpicker-features-radcolorselector-colorselector-populating-block_9-cs
        }

        private void SetStandardPaletteItemsSource()
        {
            // >> radcolorpicker-features-radcolorselector-colorselector-populating-block_11-cs
            RadColorSelector colorSelector = new RadColorSelector();
            colorSelector.StandardPaletteVisibility = Visibility.Visible;
            Collection<Color> colors = new Collection<Color>();
            colors.Add(Colors.Red);
            colors.Add(Colors.Green);
            colors.Add(Colors.Blue);
            colorSelector.StandardPaletteItemsSource = colors;
            // << radcolorpicker-features-radcolorselector-colorselector-populating-block_11-cs
        }

        private void SetHeaderPaletteItemsSource()
        {
            // >> radcolorpicker-features-radcolorselector-colorselector-populating-block_13-cs
            RadColorSelector colorSelector = new RadColorSelector();
            colorSelector.HeaderPaletteVisibility = Visibility.Visible;
            Collection<Color> colors = new Collection<Color>();
            colors.Add(Colors.Red);
            colors.Add(Colors.Green);
            colors.Add(Colors.Blue);
            colorSelector.HeaderPaletteItemsSource = colors;
            // << radcolorpicker-features-radcolorselector-colorselector-populating-block_13-cs
        }

        private void SetMainPaletteItemsSource()
        {
            // >> radcolorpicker-features-radcolorselector-colorselector-populating-block_15-cs
            RadColorSelector colorSelector = new RadColorSelector();
            Collection<Color> colors = new Collection<Color>();
            colors.Add(Colors.Red);
            colors.Add(Colors.Green);
            colors.Add(Colors.Blue);
            colorSelector.MainPaletteItemsSource = colors;
            // << radcolorpicker-features-radcolorselector-colorselector-populating-block_15-cs
        }
    }
}