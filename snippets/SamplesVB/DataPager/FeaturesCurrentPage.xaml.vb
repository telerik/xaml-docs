Imports System
Imports System.Globalization
Imports System.Windows
Imports System.Windows.Data

Namespace WpfApplication.SamplesCS.DataPager
    Public Partial Class FeaturesCurrentPage
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> raddatapager-features-current-page-block_1-vb

    Public Class IndexToNumberConverter
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            Return CInt(value) + 1
        End Function
        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Return CInt(value) - 1
        End Function
    End Class
    ' << raddatapager-features-current-page-block_1-vb
End Namespace
