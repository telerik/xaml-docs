Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.AutoCompleteBox
    Public Partial Class FeaturesSelection
        Inherits Window
        Private autoComplete As RadAutoCompleteBox = New RadAutoCompleteBox()
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radautocompletebox-features-selection-example_1_working_with_selecteditem_and_selecteditems-vb
        Private Sub AutoComplete_SelectionChanged(sender As Object, e As SelectionChangedEventArgs)
            Dim selectedCountries = autoComplete.SelectedItems
            Dim firstSelectedCountry = TryCast(autoComplete.SelectedItem, Country)
        End Sub
        ' << radautocompletebox-features-selection-example_1_working_with_selecteditem_and_selecteditems-vb
        Private Class Country
        End Class
    End Class
End Namespace
