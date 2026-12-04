Imports System
Imports System.Windows
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Windows.Data
Imports Telerik.Windows.Controls.ChartView

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class HowtoHideZerroValuesPieseries
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class
    ' >> radchartview-howto-hide-zerro-values-pieseries-example_2_custom_ivalueconverter-xaml
    Public Class OpacityConverter
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            Dim slicesValue As Double = Double.Parse(value.ToString())
            If slicesValue = 0 Then
                Return 0
            End If
            Return 1
        End Function

        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class
    ' << radchartview-howto-hide-zerro-values-pieseries-example_2_custom_ivalueconverter-xaml

    ' >> radchartview-howto-hide-zerro-values-pieseries-example_4_override_the_getlabelconnector_method_of_pieseries-vb
    Public Class CustomPieSeries
        Inherits PieSeries
        Protected Overrides Function GetLabelConnector(info As ChartSeriesLabelPositionInfo) As List(Of Point)
            Dim label = info.DataPoint.Label.ToString()
            If Equals(label, "0%") Then
                Return New List(Of Point)() From {
                    New Point(),
                    New Point()
                }
            End If
            Return MyBase.GetLabelConnector(info)
        End Function
    End Class
    ' << radchartview-howto-hide-zerro-values-pieseries-example_4_override_the_getlabelconnector_method_of_pieseries-vb
End Namespace
