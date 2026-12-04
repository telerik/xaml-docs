Imports System
Imports System.Windows
Imports System.Windows.Data

Namespace WpfApplication.SamplesCS.MaskedInput
    ' >> radmaskedinput-features-common-block_3-vb
    Public Class NumericValueToTextConverter
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            If value IsNot Nothing Then
                Dim doubleValue = 0R
                Dim decimalValue = 0D
                If Double.TryParse(value.ToString(), NumberStyles.Number, culture, doubleValue) Then
                    Return "Double Value: " & doubleValue.ToString("n4")
                ElseIf Decimal.TryParse(value.ToString(), NumberStyles.Any, culture, decimalValue) Then
                    Return "Decimal Value: " & decimalValue.ToString("c4")
                Else
                    Return value.ToString()
                End If
            Else
                Return value
            End If
        End Function
        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class
    ' << radmaskedinput-features-common-block_3-vb

    Public Partial Class FeaturesCommon
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

    End Class
End Namespace
