using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RibbonView
{
    public partial class HowToHowtoChangeTitle : Window
    {
        public HowToHowtoChangeTitle()
        {
            this.InitializeComponent();

            // >> radribbonview-how-to-howto-change-title-block_2-cs
            xRibbonView.Title = "RadRibbonView Demo";
            // << radribbonview-how-to-howto-change-title-block_2-cs
        }


    }
}