Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Windows.Data

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FilteringHowToHowtoCreateACustomFieldFilterEditor
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-filtering-how-to-howto-create-a-custom-field-filter-editor-example_1_overriding_the_createfieldfiltereditor_method-vb
        Public Class MyDateTimeColumn
            Inherits GridViewDataColumn
            Public Overrides Function CreateFieldFilterEditor() As FrameworkElement
                Dim dateTimePicker As RadDateTimePicker = New RadDateTimePicker()

                ' This binding will transfer the significant property of your editor to the filtering view model.
                Dim selectedValueBinding As Binding = New Binding("Value")
                selectedValueBinding.Mode = BindingMode.TwoWay
                selectedValueBinding.FallbackValue = Nothing
                selectedValueBinding.Converter = New DateTimeFilterEditorConverter()

                dateTimePicker.SetBinding(RadDateTimePicker.SelectedValueProperty, selectedValueBinding)

                Return dateTimePicker
            End Function

            Private Class DateTimeFilterEditorConverter
                Implements IValueConverter
                Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
                    If Equals(value, Telerik.Windows.Data.OperatorValueFilterDescriptorBase.UnsetValue) Then
                        ' When the filter is turned off this is what your editor will get.
                        Return Nothing
                    End If

                    Return value
                End Function

                Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
                    If value Is Nothing Then
                        ' When your editor want to turn off the filter this is what it should return.
                        Return Telerik.Windows.Data.OperatorValueFilterDescriptorBase.UnsetValue
                    End If

                    Return value
                End Function
            End Class
        End Class
        ' << radgridview-filtering-how-to-howto-create-a-custom-field-filter-editor-example_1_overriding_the_createfieldfiltereditor_method-vb
    End Class
End Namespace
