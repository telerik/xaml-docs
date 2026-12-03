using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.ProgressBar
{
    public partial class StylingAndAppearanceChangingColors : Window
    {
        public StylingAndAppearanceChangingColors()
        {
            this.InitializeComponent();
        }

        private void SetColors()
        {
            // >> radprogressbar-styling-and-appearance-changing-colors-block_2-cs
            RadProgressBar myProgressBar = new RadProgressBar();
            // Set Background directly 
            myProgressBar.Background = new SolidColorBrush(Colors.Yellow);
            // Set Background using a Style
            Style myStyle = new Style(typeof(RadProgressBar));
            myStyle.Setters.Add(new Setter(RadProgressBar.BackgroundProperty, new SolidColorBrush(Colors.Yellow)));
            myProgressBar.Style = myStyle;
            // << radprogressbar-styling-and-appearance-changing-colors-block_2-cs

            // >> radprogressbar-styling-and-appearance-changing-colors-block_4-cs
            // Set Foreground directly
            myProgressBar.Foreground = new SolidColorBrush(Colors.Yellow);
            // Set Foreground using a Style
            Style myStyle2 = new Style(typeof(RadProgressBar));
            myStyle2.Setters.Add(new Setter(RadProgressBar.ForegroundProperty, new SolidColorBrush(Colors.Yellow)));
            myProgressBar.Value = 50;
            myProgressBar.Style = myStyle2;
            // << radprogressbar-styling-and-appearance-changing-colors-block_4-cs

            // >> radprogressbar-styling-and-appearance-changing-colors-block_6-cs
            // Set BorderBrush  directly
            myProgressBar.BorderBrush = new SolidColorBrush(Colors.Red);
            // Set BorderBrush using a Style
            Style myStyle3 = new Style(typeof(RadProgressBar));
            myStyle3.Setters.Add(new Setter(RadProgressBar.BorderBrushProperty, new SolidColorBrush(Colors.Red)));
            myProgressBar.Value = 50;
            myProgressBar.Style = myStyle3;
            // << radprogressbar-styling-and-appearance-changing-colors-block_6-cs
        }

    }
}