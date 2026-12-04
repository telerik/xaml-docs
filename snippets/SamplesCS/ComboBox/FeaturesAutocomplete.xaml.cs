using System;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ComboBox;

namespace WpfApplication.SamplesCS.ComboBox
{
    public partial class FeaturesAutocomplete : Window
    {
        public FeaturesAutocomplete()
        {
            this.InitializeComponent();
            // >> radcombobox-features-autocomplete-set_autocompletetimeout_property-cs
            Telerik.Windows.Controls.TextSearch.AutoCompleteTimeout = TimeSpan.FromSeconds(2);
            // << radcombobox-features-autocomplete-set_autocompletetimeout_property-cs

            // >> radcombobox-features-autocomplete-disable_autocomplete_mechanism_in_code_behind-cs
            radComboBox.IsTextSearchEnabled = false;
            // << radcombobox-features-autocomplete-disable_autocomplete_mechanism_in_code_behind-cs

            // >> radcombobox-features-autocomplete-disable_autocomplete_item_selection_in_code_behind-cs
            radComboBox.CanAutocompleteSelectItems = false;
            // << radcombobox-features-autocomplete-disable_autocomplete_item_selection_in_code_behind-cs

            // >> radcombobox-features-autocomplete-set_the_autocompleteselectionmode_in_code_behind-cs
            radComboBox.AutoCompleteSelectionMode = ComboBoxAutoCompleteSelectionMode.FullMatch;
            // << radcombobox-features-autocomplete-set_the_autocompleteselectionmode_in_code_behind-cs
        }


    }
}