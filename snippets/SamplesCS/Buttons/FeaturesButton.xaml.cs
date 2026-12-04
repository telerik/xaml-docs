using System;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Buttons
{
    public partial class FeaturesButton : Window
    {
        public FeaturesButton()
        {
            this.InitializeComponent();
        }

        // >> radbuttons-features-button-block_2-cs
        RadButton radButton = new RadButton() { Content = "Click Me!" };
        // << radbuttons-features-button-block_2-cs

        // >> radbuttons-features-button-block_4-cs
        private void RadButton_Click(object sender, RoutedEventArgs e)
        {
            //implement your logic here
        }
        // << radbuttons-features-button-block_4-cs
    }
}