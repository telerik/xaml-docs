using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.ColorPicker
{
    public partial class FeaturesRadcolorpaletteviewPaletteviewPopulating : Window
    {
        public FeaturesRadcolorpaletteviewPaletteviewPopulating()
        {
            this.InitializeComponent();
        }

        private void CreateColorPaletteView()
        {
            // >> radcolorpicker-features-radcolorpaletteview-paletteview-populating-block_2-cs
            RadColorPaletteView colorPaletteView = new RadColorPaletteView();
            // << radcolorpicker-features-radcolorpaletteview-paletteview-populating-block_2-cs
        }

        private void SetPalette()
        {
            // >> radcolorpicker-features-radcolorpaletteview-paletteview-populating-block_5-cs
            RadColorPaletteView colorPaletteView = new RadColorPaletteView();
            colorPaletteView.Palette = ColorPreset.Office;
            // << radcolorpicker-features-radcolorpaletteview-paletteview-populating-block_5-cs
        }

        private void SetItemsSource()
        {
            // >> radcolorpicker-features-radcolorpaletteview-paletteview-populating-block_7-cs
            RadColorPaletteView colorPaletteView = new RadColorPaletteView();
            Collection<Color> colors = new Collection<Color>();
            colors.Add(Colors.Red);
            colors.Add(Colors.Green);
            colors.Add(Colors.Blue);
            colorPaletteView.ItemsSource = colors;
            // << radcolorpicker-features-radcolorpaletteview-paletteview-populating-block_7-cs
        }
    }
}