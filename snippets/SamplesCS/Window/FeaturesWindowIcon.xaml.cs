using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System;

namespace WpfApplication.SamplesCS.RadWindowCode
{
    public partial class FeaturesWindowIcon : Window
    {


        public FeaturesWindowIcon()
        {
            this.InitializeComponent();
        }

        private void SetIconFromImage()
        {
            // >> radwindow-features-window-icon-block_1-cs
            RadWindow radWindow = new RadWindow();
            radWindow.Icon = new Image()
            {
                Source = new BitmapImage(new Uri("../../Images/WindowIcon.png", UriKind.Relative))
            };
            // << radwindow-features-window-icon-block_1-cs
        }

        private void SetIconTemplate()
        {
            // >> radwindow-features-window-icon-block_4-cs
            RadWindow radWindow = new RadWindow();
            radWindow.IconTemplate = this.Resources["WindowIconTemplate"] as DataTemplate;
            // << radwindow-features-window-icon-block_4-cs
        }

        private void SetIconMargin()
        {
            // >> radwindow-features-window-icon-block_7-cs
            this.radWindow.IconMargin = new Thickness(5, 0, 0, 0);
            // << radwindow-features-window-icon-block_7-cs
        }

    }
}