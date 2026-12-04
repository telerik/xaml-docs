using System;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Buttons
{
    public partial class FeaturesRadbuttonRadioButton : Window
    {
        public FeaturesRadbuttonRadioButton()
        {
            this.InitializeComponent();
        }

        // >> radbuttons-features-radbutton-radio-button-example_2_defining_a_button_in_code-cs
        RadRadioButton radRadioButton = new RadRadioButton() { Content = "Radio Item" };
        // << radbuttons-features-radbutton-radio-button-example_2_defining_a_button_in_code-cs

        // >> radbuttons-features-radbutton-radio-button-example_2_defining_a_button_in_code-cs
        private void RadRadioButton_Checked(object sender, RoutedEventArgs e)
        {
            //implement your logic here
        }
        // << radbuttons-features-radbutton-radio-button-example_2_defining_a_button_in_code-cs
    }
}