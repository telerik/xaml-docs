using System;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Buttons
{
    public partial class FeaturesDropdownButton : Window
    {
        public FeaturesDropdownButton()
        {
            this.InitializeComponent();
        }

        // >> radbuttons-features-dropdown-button-block_2-cs
        RadDropDownButton radDropDownButton = new RadDropDownButton() { Content = "Click Me!" };
        // << radbuttons-features-dropdown-button-block_2-cs
    }
}