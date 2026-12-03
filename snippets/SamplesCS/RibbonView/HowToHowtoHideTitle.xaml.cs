using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RibbonView
{
    public partial class HowToHowtoHideTitle : Window
    {
        public HowToHowtoHideTitle()
        {
            this.InitializeComponent();
            // >> radribbonview-how-to-howto-hide-title-block_2-cs
            xRibbonView.TitleBarVisibility = Visibility.Collapsed;
            // << radribbonview-how-to-howto-hide-title-block_2-cs
        }



    }
}