using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Input;
using System;

namespace WpfApplication.SamplesCS.Timeline
{
    public partial class FeaturesConversionApi : Window
    {
        public FeaturesConversionApi()
        {
            this.InitializeComponent();
        }

        private RadTimeline radTimeline;

        // >> radtimeline-features-conversion-api-block_1-cs
        private void UIElement_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Point mousePosition = e.GetPosition(radTimeline);
            DateTime date = radTimeline.ConvertPointToDateTime(mousePosition);
        }
        // << radtimeline-features-conversion-api-block_1-cs

    }
}