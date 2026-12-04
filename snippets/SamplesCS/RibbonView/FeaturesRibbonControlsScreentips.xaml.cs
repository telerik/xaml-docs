using System;
using System.Windows;
using System.Windows.Media.Imaging;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.RibbonView
{
    public partial class FeaturesRibbonControlsScreentips : Window
    {
        public FeaturesRibbonControlsScreentips()
        {
            this.InitializeComponent();
            // >> radribbonview-features-ribbon-controls-screentips-block_2-cs
            ScreenTip.SetTitle(this.radRibbonGroupClipboard, "Clipboard");
            // << radribbonview-features-ribbon-controls-screentips-block_2-cs

            // >> radribbonview-features-ribbon-controls-screentips-block_5-cs
            ScreenTip.SetTitle(this.radRibbonGroupClipboard, "Clipboard");
            ScreenTip.SetDescription(this.radRibbonGroupClipboard, "Show the Clipboard Task options.");
            // << radribbonview-features-ribbon-controls-screentips-block_5-cs

            // >> radribbonview-features-ribbon-controls-screentips-block_8-cs
            ScreenTip.SetTitle(this.radRibbonGroupClipboard, "Clipboard");
            ScreenTip.SetDescription(this.radRibbonGroupClipboard, "Show the Clipboard Task options.");
            ScreenTip.SetIcon(this.radRibbonGroupClipboard, new BitmapImage(new Uri("Images/IconMSOffice/ClipboardScreenTipIcon.png", UriKind.Relative)));
            // << radribbonview-features-ribbon-controls-screentips-block_8-cs

            // >> radribbonview-features-ribbon-controls-screentips-block_11-cs
            ScreenTip.SetTitle(this.radRibbonGroupClipboard, "Clipboard");
            ScreenTip.SetInitialShowDelay(this.radRibbonGroupClipboard, 3000);
            ScreenTip.SetBetweenShowDelay(this.radRibbonGroupClipboard, 1000);
            // << radribbonview-features-ribbon-controls-screentips-block_11-cs
        }



    }
}