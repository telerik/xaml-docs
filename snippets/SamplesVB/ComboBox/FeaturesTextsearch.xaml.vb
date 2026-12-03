Imports System
Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.ComboBox
    Public Partial Class FeaturesTextsearch
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radcombobox-features-textsearch-example_1_setting_textsearch_autocompletetimeout-vb
            TextSearch.AutoCompleteTimeout = TimeSpan.FromSeconds(2)
            ' << radcombobox-features-textsearch-example_1_setting_textsearch_autocompletetimeout-vb
        End Sub


    End Class
End Namespace
