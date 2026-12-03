using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Windows.Media;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.ColorPicker
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
        }

        private RadColorPicker colorPicker;

        private void SetSelectedColor()
        {
            // >> radcolorpicker-getting-started-example_2-cs
            RadColorPicker colorPicker = new RadColorPicker();
            colorPicker.SelectedColor = Colors.Red;
            // << radcolorpicker-getting-started-example_2-cs
        }

        private void SubscribeToSelectedColorChanged()
        {
            // >> radcolorpicker-getting-started-example_3-cs
            colorPicker.SelectedColorChanged += new EventHandler(RadColorPicker_SelectedColorChanged1);

            void RadColorPicker_SelectedColorChanged1(object sender, EventArgs e)
            {
                RadColorPicker colorPicker = sender as RadColorPicker;
                Color selectedColor = colorPicker.SelectedColor;
            }
            // << radcolorpicker-getting-started-example_3-cs
        }

        private void SetMainPalette()
        {
            // >> radcolorpicker-getting-started-example_4-cs
            RadColorPicker colorPicker = new RadColorPicker();
            colorPicker.MainPalette = ColorPreset.Grayscale;
            // << radcolorpicker-getting-started-example_4-cs
        }

        private void SetHeaderPalette()
        {
            // >> radcolorpicker-getting-started-example_7-cs
            RadColorPicker colorPicker = new RadColorPicker();
            colorPicker.HeaderPalette = ColorPreset.Office;
            // << radcolorpicker-getting-started-example_7-cs
        }

        private void SetStandardPalette()
        {
            // >> radcolorpicker-getting-started-example_9-cs
            RadColorPicker colorPicker = new RadColorPicker();
            colorPicker.StandardPalette = ColorPreset.Standard;
            // << radcolorpicker-getting-started-example_9-cs
        }

        private void SetStandardPaletteItemsSource()
        {
            // >> radcolorpicker-getting-started-example_11-cs
            RadColorPicker colorPicker = new RadColorPicker();
            colorPicker.StandardPaletteVisibility = Visibility.Visible;
            Collection<Color> colors = new Collection<Color>();
            colors.Add(Colors.Red);
            colors.Add(Colors.Green);
            colors.Add(Colors.Blue);
            colorPicker.StandardPaletteItemsSource = colors;
            // << radcolorpicker-getting-started-example_11-cs
        }

        private void SetHeaderPaletteItemsSource()
        {
            // >> radcolorpicker-getting-started-example_13-cs
            RadColorPicker colorPicker = new RadColorPicker();
            colorPicker.HeaderPaletteVisibility = Visibility.Visible;
            Collection<Color> colors = new Collection<Color>();
            colors.Add(Colors.Red);
            colors.Add(Colors.Green);
            colors.Add(Colors.Blue);
            colorPicker.HeaderPaletteItemsSource = colors;
            // << radcolorpicker-getting-started-example_13-cs
        }

        private void SetMainPaletteItemsSource()
        {
            // >> radcolorpicker-getting-started-example_15-cs
            RadColorPicker colorPicker = new RadColorPicker();
            Collection<Color> colors = new Collection<Color>();
            colors.Add(Colors.Red);
            colors.Add(Colors.Green);
            colors.Add(Colors.Blue);
            colorPicker.MainPaletteItemsSource = colors;
            // << radcolorpicker-getting-started-example_15-cs
        }
    }
}