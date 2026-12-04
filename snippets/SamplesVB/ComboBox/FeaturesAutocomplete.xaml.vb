Imports System
Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.ComboBox

Namespace WpfApplication.SamplesCS.ComboBox
    Public Partial Class FeaturesAutocomplete
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radcombobox-features-autocomplete-set_autocompletetimeout_property-vb
            TextSearch.AutoCompleteTimeout = TimeSpan.FromSeconds(2)
            ' << radcombobox-features-autocomplete-set_autocompletetimeout_property-vb

            ' >> radcombobox-features-autocomplete-disable_autocomplete_mechanism_in_code_behind-vb
            Me.radComboBox.IsTextSearchEnabled = False
            ' << radcombobox-features-autocomplete-disable_autocomplete_mechanism_in_code_behind-vb

            ' >> radcombobox-features-autocomplete-disable_autocomplete_item_selection_in_code_behind-vb
            Me.radComboBox.CanAutocompleteSelectItems = False
            ' << radcombobox-features-autocomplete-disable_autocomplete_item_selection_in_code_behind-vb

            ' >> radcombobox-features-autocomplete-set_the_autocompleteselectionmode_in_code_behind-vb
            Me.radComboBox.AutoCompleteSelectionMode = ComboBoxAutoCompleteSelectionMode.FullMatch
            ' << radcombobox-features-autocomplete-set_the_autocompleteselectionmode_in_code_behind-vb
        End Sub


    End Class
End Namespace
