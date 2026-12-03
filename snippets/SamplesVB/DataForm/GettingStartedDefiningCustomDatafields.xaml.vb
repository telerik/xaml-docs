Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Data
Imports System.Windows.Controls
Imports System

Namespace WpfApplication.SamplesCS.DataForm
    Public Partial Class GettingStartedDefiningCustomDatafields
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    Public Class InvertedBooleanConverter
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            Return Not CBool(value)
        End Function
        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Return Not CBool(value)
        End Function
    End Class

    ' >> raddataform-getting-started-defining-custom-datafields-example_1_creating_the_dataformnumericupdownfield_class-vb
    Public Class DataFormNumericUpDownField
        Inherits DataFormDataField
        Protected Overrides Function GetControlBindingProperty() As DependencyProperty
            Return RadRangeBase.ValueProperty
        End Function
        Protected Overrides Function GetControl() As Control
            Dim dependencyProperty As DependencyProperty = GetControlBindingProperty()
            Dim numericUpDown As RadNumericUpDown = New RadNumericUpDown()
            If DataMemberBinding IsNot Nothing Then
                Dim binding = DataMemberBinding
                numericUpDown.SetBinding(dependencyProperty, binding)
            End If
            numericUpDown.SetBinding(IsEnabledProperty, New Binding("IsReadOnly") With {
                .Source = Me,
                .Converter = New InvertedBooleanConverter()
            })
            Return numericUpDown
        End Function
    End Class
    ' << raddataform-getting-started-defining-custom-datafields-example_1_creating_the_dataformnumericupdownfield_class-vb

    Public Partial Class GettingStartedDefiningCustomDatafields
        ' >> raddataform-getting-started-defining-custom-datafields-example_3_handling_the_autogeneratingfield_event-vb
        Private Sub RadDataForm_AutoGeneratingField(sender As Object, e As Telerik.Windows.Controls.Data.DataForm.AutoGeneratingFieldEventArgs)
            If e.DataField.Label.Equals("Number") Then
                e.DataField = New DataFormNumericUpDownField() With {
                    .Label = e.DataField.Label,
                    .DataMemberBinding = e.DataField.DataMemberBinding
                }
            End If
        End Sub
        ' << raddataform-getting-started-defining-custom-datafields-example_3_handling_the_autogeneratingfield_event-vb
    End Class
End Namespace
