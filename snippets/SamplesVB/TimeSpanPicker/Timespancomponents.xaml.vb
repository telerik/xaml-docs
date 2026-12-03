Imports Telerik.Windows.Controls
Imports System.Windows
Imports System

Namespace WpfApplication.SamplesCS.TimeSpanPicker
    Public Partial Class Timespancomponents
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block2Wrapper()
            ' >> radtimespanpicker-timespancomponents-block_2-vb
            Dim timeSpanPicker As RadTimeSpanPicker = New RadTimeSpanPicker()
            Dim dayComponent As DayTimeSpanComponent = New DayTimeSpanComponent()
            Dim hourComponent As HourTimeSpanComponent = New HourTimeSpanComponent()
            Dim minuteComponent As MinuteTimeSpanComponent = New MinuteTimeSpanComponent()
            Dim secondComponent As SecondTimeSpanComponent = New SecondTimeSpanComponent()
            Dim millisecondComponent As MillisecondTimeSpanComponent = New MillisecondTimeSpanComponent()
            timeSpanPicker.TimeSpanComponents.Add(dayComponent)
            timeSpanPicker.TimeSpanComponents.Add(hourComponent)
            timeSpanPicker.TimeSpanComponents.Add(minuteComponent)
            timeSpanPicker.TimeSpanComponents.Add(secondComponent)
            timeSpanPicker.TimeSpanComponents.Add(millisecondComponent)
            ' << radtimespanpicker-timespancomponents-block_2-vb
        End Sub

    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TimeSpanPicker
    ' >> radtimespanpicker-timespancomponents-block_4-vb
    Public Class WeekTimeSpanComponent
        Inherits StepTimeSpanComponentBase
        Protected Overrides Function CreateInstanceCore() As Freezable
            Return New WeekTimeSpanComponent()
        End Function
        '....
        ' << radtimespanpicker-timespancomponents-block_4-vb

        ' >> radtimespanpicker-timespancomponents-block_6-vb
        Public Overrides Function GetTicksFromItem(item As Object) As Long
            If item IsNot Nothing Then
                Dim ticksForOneUnitMultiplier = 7
                Dim selectedItemDecimal As Decimal
                If Decimal.TryParse(item.ToString(), selectedItemDecimal) Then
                    Return TimeSpan.FromDays(ticksForOneUnitMultiplier * selectedItemDecimal).Ticks
                End If
            End If

            Return 0
        End Function
        ' << radtimespanpicker-timespancomponents-block_6-vb

    End Class
End Namespace
