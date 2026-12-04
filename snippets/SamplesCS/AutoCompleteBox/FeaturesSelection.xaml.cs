using System;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.AutoCompleteBox
{
    public partial class FeaturesSelection : Window
    {
        RadAutoCompleteBox autoComplete = new RadAutoCompleteBox();
        public FeaturesSelection()
        {
            this.InitializeComponent();
        }

        // >> radautocompletebox-features-selection-example_1_working_with_selecteditem_and_selecteditems-cs
        private void AutoComplete_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedCountries = autoComplete.SelectedItems;
            var firstSelectedCountry = autoComplete.SelectedItem as Country;
        }
        // << radautocompletebox-features-selection-example_1_working_with_selecteditem_and_selecteditems-cs
        private class Country
        {
        }
    }
}