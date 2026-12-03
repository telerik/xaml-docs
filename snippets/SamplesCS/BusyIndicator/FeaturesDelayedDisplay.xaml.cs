using Telerik.Windows.Controls;
using System;
using System.Windows;

namespace WpfApplication.SamplesCS.BusyIndicator
{
    public partial class FeaturesDelayedDisplay : Window
    {
        public FeaturesDelayedDisplay()
        {
            this.InitializeComponent();
        }

        // >> radbusyindicator-features-delayed-display-enable_radbusyindicator-cs
        private void showIndicatorButton_Click(object sender, RoutedEventArgs e)
        {
            this.radBusyIndicator.IsBusy = true;
        }
        // << radbusyindicator-features-delayed-display-enable_radbusyindicator-cs
    }
}