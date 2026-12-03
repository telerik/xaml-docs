using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.PanelBar
{
    public partial class StylingAndAppearanceChangingColors : Window
    {
        public StylingAndAppearanceChangingColors()
        {
            this.InitializeComponent();
            // >> radpanelbar-styling-and-appearance-changing-colors-block_2-cs
            RadPanelBar myPanelBar = new RadPanelBar()
            {
                Background = new SolidColorBrush(Color.FromArgb(0xFF, 0xBA, 0xDD, 0x27))
            };
            // << radpanelbar-styling-and-appearance-changing-colors-block_2-cs

            // >> radpanelbar-styling-and-appearance-changing-colors-block_4-cs
            myPanelBar.Foreground = new SolidColorBrush(Colors.Red);
            // << radpanelbar-styling-and-appearance-changing-colors-block_4-cs

            // >> radpanelbar-styling-and-appearance-changing-colors-block_6-cs
            myPanelBar.BorderThickness = new Thickness(2);
            myPanelBar.BorderBrush = new SolidColorBrush(Colors.Red);
            // << radpanelbar-styling-and-appearance-changing-colors-block_6-cs
        }



    }
}