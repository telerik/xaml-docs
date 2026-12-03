using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Media;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.ColorPicker
{
    public partial class HowtoRadcolorpickedCustomTooltip : Window
    {
        public HowtoRadcolorpickedCustomTooltip()
        {
            this.InitializeComponent();
        }

        // >> radcolorpicker-howto-radcolorpicked-custom-tooltip-block_1-cs
        public class ColorModel : ViewModelBase
        {
            private Color currColor;
            public Color CustomColor
            {
                get { return this.currColor; }
                set
                {
                    if (this.currColor != value)
                    {
                        this.currColor = value;
                        this.OnPropertyChanged("CustomColor");
                    }
                }
            }

            public string ToolTipString { get; set; }
        }
        // << radcolorpicker-howto-radcolorpicked-custom-tooltip-block_1-cs

        // >> radcolorpicker-howto-radcolorpicked-custom-tooltip-block_2-cs
        public class MainViewModel : ViewModelBase
        {
            private ObservableCollection<ColorModel> mainPaletteColors;
            private ObservableCollection<ColorModel> headerPaletteColors;
            private ObservableCollection<ColorModel> standardPaletteColors;
        }
        // << radcolorpicker-howto-radcolorpicked-custom-tooltip-block_2-cs
    }
}