using System;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Buttons
{
    public partial class FeaturesToggleSwitchButton : Window
    {
        public FeaturesToggleSwitchButton()
        {
            this.InitializeComponent();
        }

        // >> radbuttons-features-toggle-switch-button-defining_a_toggle_switch_button_in_code-cs
        RadToggleSwitchButton radToggleSwitchButton = new RadToggleSwitchButton() { CheckedContent = "ON", UncheckedContent = "OFF" };
        // << radbuttons-features-toggle-switch-button-defining_a_toggle_switch_button_in_code-cs
    }
}