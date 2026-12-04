Imports System.Windows
Imports System
' >> radtimeline-features-formatter-provider-block_3-vb
Imports Telerik.Windows.Controls.TimeBar

Namespace WpfApplication.SamplesCS.Timeline
    Public Partial Class FeaturesFormatterProvider
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

    End Class
End Namespace

Namespace WpfApplication.SamplesCS.Timeline

    Public Class HourFormatterProvider
        Implements IIntervalFormatterProvider
        Private Shared formatters As Func(Of Date, String)()
        Private intervalSpanFormatters As Func(Of Date, String)()

        Shared Sub New()
            formatters = New Func(Of Date, String)() {Function([date]) [date].ToString("H:mm"), Function([date]) [date].ToString("HH")}
        End Sub

        Public Function GetFormatters(interval As IntervalBase) As Func(Of Date, String)() Implements IIntervalFormatterProvider.GetFormatters
            Return formatters
        End Function

        Public Function GetIntervalSpanFormatters(interval As IntervalBase) As Func(Of Date, String)() Implements IIntervalFormatterProvider.GetIntervalSpanFormatters
            If intervalSpanFormatters Is Nothing Then
                intervalSpanFormatters = New Func(Of Date, String)() {Function([date]) String.Format("{0} - {1}", [date].ToString("dddd H:mm"), interval.IncrementByCurrentInterval([date]).ToString("H:mm"))}
            End If

            Return intervalSpanFormatters
        End Function
    End Class
    ' << radtimeline-features-formatter-provider-block_3-vb

    Public Class WeekFormatterProvider
        Implements IIntervalFormatterProvider
        Public Function GetFormatters(interval As IntervalBase) As Func(Of Date, String)() Implements IIntervalFormatterProvider.GetFormatters
            Return New Func(Of Date, String)() {Function([date]) [date].ToString("MMM dd")}
        End Function

        Public Function GetIntervalSpanFormatters(interval As IntervalBase) As Func(Of Date, String)() Implements IIntervalFormatterProvider.GetIntervalSpanFormatters
            Return New Func(Of Date, String)() {Function([date]) [date].ToString("MMM dd")}
        End Function
    End Class

    Public Class DayFormatterProvider
        Implements IIntervalFormatterProvider
        Public Function GetFormatters(interval As IntervalBase) As Func(Of Date, String)() Implements IIntervalFormatterProvider.GetFormatters
            Return New Func(Of Date, String)() {Function([date]) [date].ToString("dd")}
        End Function

        Public Function GetIntervalSpanFormatters(interval As IntervalBase) As Func(Of Date, String)() Implements IIntervalFormatterProvider.GetIntervalSpanFormatters
            Return New Func(Of Date, String)() {Function([date]) [date].ToString("dd")}
        End Function
    End Class
End Namespace
