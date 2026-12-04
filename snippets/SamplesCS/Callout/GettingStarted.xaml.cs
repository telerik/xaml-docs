using System;
using System.Windows;
using System.Windows.Media;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Callout
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
        }

        // >> radcallout-getting-started-example_3_setting_radcallout_in_code_behind-cs
        private void RadButton_Click(object sender, RoutedEventArgs e)
        {
            RadCallout callout = new RadCallout() { Background = Brushes.DeepSkyBlue, Content = "My Callout" };

            CalloutPopupSettings settings = new CalloutPopupSettings()
            {
                Placement = System.Windows.Controls.Primitives.PlacementMode.Top,
            };

            CalloutPopupService.Show(callout, sender as FrameworkElement, settings);
        }
        // << radcallout-getting-started-example_3_setting_radcallout_in_code_behind-cs
    }
}