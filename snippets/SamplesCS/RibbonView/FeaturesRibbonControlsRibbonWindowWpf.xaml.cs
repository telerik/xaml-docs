using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RibbonView
{
    public partial class FeaturesRibbonControlsRibbonWindowWpf : Window
    {
        public FeaturesRibbonControlsRibbonWindowWpf()
        {
            this.InitializeComponent();
        }

        // >> radribbonview-features-ribbon-controls-ribbon-window-wpf-block_2-cs
        public partial class MainWindow : RadRibbonWindow
        {
            // code
        }
        // << radribbonview-features-ribbon-controls-ribbon-window-wpf-block_2-cs



    }
    // >> radribbonview-features-ribbon-controls-ribbon-window-wpf-block_6-cs
    public partial class MainWindow : RadRibbonWindow
    {
        static MainWindow()
        {
            RadRibbonWindow.IsWindowsThemeEnabled = false;
        }
        public MainWindow()
        {
            //code 
        }
    }
    // << radribbonview-features-ribbon-controls-ribbon-window-wpf-block_6-cs
}