using System;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Buttons
{
    public partial class FeaturesSplitButton : Window
    {
        public FeaturesSplitButton()
        {
            this.InitializeComponent();
        }

        // >> radbuttons-features-split-button-defining_a_button_in_code-cs
        RadSplitButton radSplitButton = new RadSplitButton() { Content = "Click Me!" };
        // << radbuttons-features-split-button-defining_a_button_in_code-cs
    }
}