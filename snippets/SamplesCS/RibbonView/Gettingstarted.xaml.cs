using System;
using System.Windows;
using System.Windows.Media.Imaging;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.RibbonView
{
    public partial class Gettingstarted : Window
    {
        private string appIconStringPath;

        public Gettingstarted()
        {
            this.InitializeComponent();

            // >> radribbonview-gettingstarted-block_3-cs
            RadRibbonView ribbonView = new RadRibbonView();
            ribbonView.Items.Add(new RadRibbonTab() { Header = "Home" });
            ribbonView.Items.Add(new RadRibbonTab() { Header = "View" });
            ribbonView.Items.Add(new RadRibbonTab() { Header = "Insert" });
            ribbonView.Items.Add(new RadRibbonTab() { Header = "References" });
            // << radribbonview-gettingstarted-block_3-cs

            // >> radribbonview-gettingstarted-block_8-cs
            RadRibbonView ribbonView1 = new RadRibbonView();
            ribbonView1.ApplicationButtonImageSource = new BitmapImage(new Uri(appIconStringPath));
            // << radribbonview-gettingstarted-block_8-cs
        }


    }
}