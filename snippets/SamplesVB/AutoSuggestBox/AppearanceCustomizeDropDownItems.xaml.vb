Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Windows
Imports System.Windows.Controls
Imports WpfApplication.SamplesCS.AutoSuggestBox.AppearanceCustomizeDropDownItems

Namespace WpfApplication.SamplesCS.AutoSuggestBox
    Public Partial Class AppearanceCustomizeDropDownItems
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub



        ' >> radautosuggestbox-appearance-customize-drop-down-items-example_4_creating_data_model_for_the_items-vb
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
        End Class

        Public Class CountryInfo
            Public Property Name As String
        End Class
        ' << radautosuggestbox-appearance-customize-drop-down-items-example_4_creating_data_model_for_the_items-vb


    End Class

    ' >> radautosuggestbox-appearance-customize-drop-down-items-example_2_implementing_the_template_selector-vb
    Public Class AutoSuggestBoxItemTemplateSelector
        Inherits DataTemplateSelector
        Public Property DefaultTemplate As DataTemplate
        Public Property AlternateTemplate As DataTemplate

        Public Overrides Function SelectTemplate(item As Object, container As DependencyObject) As DataTemplate
            Dim dataItem = CType(item, CountryInfo)
            If dataItem.Name.Equals("Bulgaria") Then
                Return AlternateTemplate
            End If
            Return DefaultTemplate
        End Function
    End Class
    ' << radautosuggestbox-appearance-customize-drop-down-items-example_2_implementing_the_template_selector-vb
End Namespace
