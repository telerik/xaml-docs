using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Input;
using System;

namespace WpfApplication.SamplesCS.TimeBar
{
    public partial class FeaturesConversionApi : Window
    {
        public FeaturesConversionApi()
        {
            this.InitializeComponent();
        }
        RadTimeBar radTimeBar;

        // >> radtimebar-features-conversion-api-block_1-cs
        private void UIElement_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Point mousePosition = e.GetPosition(radTimeBar);
            DateTime date = radTimeBar.ConvertPointToDateTime(mousePosition);
        }
        // << radtimebar-features-conversion-api-block_1-cs

    }
}