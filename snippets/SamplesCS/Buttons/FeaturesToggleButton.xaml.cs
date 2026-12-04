using System;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Buttons
{
    public partial class FeaturesToggleButton : Window
    {
        public FeaturesToggleButton()
        {
            this.InitializeComponent();
        }

        // >> radbuttons-features-toggle-button-example_2_defining_a_button_in_code-cs
        RadToggleButton radToggleButton = new RadToggleButton() { Content = "Toggle Me!" };
        // << radbuttons-features-toggle-button-example_2_defining_a_button_in_code-cs

        // >> radbuttons-features-toggle-button-example_4_defining_a_checked_event_handler-cs
        private void RadToggleButton_Checked(object sender, RoutedEventArgs e)
        {
            //implement your logic here
        }
        // << radbuttons-features-toggle-button-example_4_defining_a_checked_event_handler-cs
    }
}