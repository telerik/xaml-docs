using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.ColorPicker
{
    public partial class FeaturesRadcolorpaletteviewPaletteviewColorPreset : Window
    {
        public FeaturesRadcolorpaletteviewPaletteviewColorPreset()
        {
            this.InitializeComponent();
        }

        // >> radcolorpicker-features-radcolorpaletteview-paletteview-color-preset-block_1-cs
        public enum ColorPreset
        {
            None,
            Default,
            Standard,
            Grayscale,
            Web216,
            ReallyWebSafe,
            // MS word named presets below
            Office,
            Apex,
            Aspect,
            Civic,
            Concourse,
            Equity,
            Flow,
            Foundry,
            Median,
            Metro,
            Module,
            Opulent,
            Oriel,
            Origin,
            Paper,
            Solstice,
            Technic,
            Trek,
            Urban,
            Verve
        }
        // << radcolorpicker-features-radcolorpaletteview-paletteview-color-preset-block_1-cs
    }
}

namespace WpfApplication.SamplesCS.ColorPicker
{
    public class FeaturesRadcolorpaletteviewPaletteviewColorPresetExample3
    {
        private void SetPalettePresets()
        {
            // >> radcolorpicker-features-radcolorpaletteview-paletteview-color-preset-block_3-cs
            RadColorPaletteView colorPaletteView = new RadColorPaletteView();
            colorPaletteView.Palette = ColorPreset.Office;
            RadColorSelector colorSelector = new RadColorSelector();
            colorSelector.MainPalette = ColorPreset.Office;
            // << radcolorpicker-features-radcolorpaletteview-paletteview-color-preset-block_3-cs
        }
    }
}