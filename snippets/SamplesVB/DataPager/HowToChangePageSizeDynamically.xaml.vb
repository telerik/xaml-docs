Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Windows
Imports System.Windows.Data

Namespace WpfApplication.SamplesCS.DataPager
    Public Partial Class HowToChangePageSizeDynamically
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> raddatapager-how-to-change-page-size-dynamically-example_1_the_ivalueconverter_responsible_for_generating_the_list_of_page_sizes-vb

    Public Class CountConverter
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            Dim itemCount = CInt(value)
            Dim result As List(Of Integer) = New List(Of Integer)()
            For i = 1 To itemCount - 1
                If i Mod 5 = 0 Then
                    result.Add(i)
                End If
            Next
            Return result
        End Function
        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Return value
        End Function
    End Class
    ' << raddatapager-how-to-change-page-size-dynamically-example_1_the_ivalueconverter_responsible_for_generating_the_list_of_page_sizes-vb
End Namespace
