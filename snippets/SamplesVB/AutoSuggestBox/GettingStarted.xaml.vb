Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Windows
Imports Telerik.Windows.Controls.AutoSuggestBox

Namespace WpfApplication.SamplesCS.AutoSuggestBox
    Public Partial Class GettingStarted
        Inherits Window
        ' >> radautosuggestbox-appearance-customize-drop-down-items-example_5_populating_the_control_with_data-vb
        Public Sub New()
            Me.InitializeComponent()
            Me.radAutoSuggestBox.ItemsSource = CountryDataProvider.Countries
        End Sub
        ' << radautosuggestbox-appearance-customize-drop-down-items-example_5_populating_the_control_with_data-vb


        ' >> radautosuggestbox-getting-started-example_1_creating_sample_data_provider-vb
        Public NotInheritable Class CountryDataProvider
            Public Shared Property Countries As List(Of CountryInfo)

            Shared Sub New()
                Countries = New List(Of CountryInfo)()
                Dim cultures = CultureInfo.GetCultures(CultureTypes.SpecificCultures)
                For Each culture In cultures
                    Dim regionInfo = New RegionInfo(culture.LCID)
                    If Not Countries.Any(Function(x) x.Name.Equals(regionInfo.EnglishName)) Then
                        Call Countries.Add(New CountryInfo() With {
                            .Name = regionInfo.EnglishName
                        })
                    End If
                Next
            End Sub

            Public Shared Function GetCountriesByText(searchText As String) As List(Of CountryInfo)
                Dim result = New List(Of CountryInfo)()
                Dim lowerText = searchText.ToLowerInvariant()
                Return Countries.Where(Function(x) x.Name.ToLowerInvariant().Contains(lowerText)).ToList()
            End Function
        End Class

        Public Class CountryInfo
            Public Property Name As String
        End Class
        ' << radautosuggestbox-getting-started-example_1_creating_sample_data_provider-vb

        ' >> radautosuggestbox-getting-started-example_3_implementing_filtering_in_the_textchanged_event_handler-vb
        Private Sub RadAutoSuggestBox_TextChanged(sender As Object, e As Telerik.Windows.Controls.AutoSuggestBox.TextChangedEventArgs)
            If e.Reason = TextChangeReason.UserInput Then
                Me.radAutoSuggestBox.ItemsSource = CountryDataProvider.GetCountriesByText(Me.radAutoSuggestBox.Text)
            End If
        End Sub
        ' << radautosuggestbox-getting-started-example_3_implementing_filtering_in_the_textchanged_event_handler-vb
    End Class
End Namespace
