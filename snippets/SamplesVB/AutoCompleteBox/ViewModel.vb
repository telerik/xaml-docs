Imports System.Windows
Imports System.Windows.Controls
Imports WpfApplication.SamplesCS.AutoCompleteBox.PopulatingWithDataBindingToObject

Namespace SamplesCS.AutoCompleteBox

    Friend Class MyViewModel

    End Class

    Friend Class ViewModel
    End Class

    ' >> radautocompletebox-styles-and-templates-customizing-drop-down-itemtemplate-example_3_custom_datatemplateselector_class-xaml
    Public Class MyDropDownItemTemplateSelector
        Inherits DataTemplateSelector
        Public Property CustomDropDownItemTemplate As DataTemplate
        Public Property RegularDropDownItemTemplate As DataTemplate

        Public Overrides Function SelectTemplate(item As Object, container As DependencyObject) As DataTemplate
            Dim country = TryCast(item, Country)
            If Equals(country.Name, "United States") Then
                Return RegularDropDownItemTemplate
            End If
            Return CustomDropDownItemTemplate
        End Function
    End Class
    ' << radautocompletebox-styles-and-templates-customizing-drop-down-itemtemplate-example_3_custom_datatemplateselector_class-xaml
End Namespace
