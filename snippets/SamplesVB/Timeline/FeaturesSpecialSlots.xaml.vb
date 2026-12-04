Imports Telerik.Windows.Controls
Imports System.Windows
' >> radtimeline-features-special-slots-block_2-vb
Imports System
Imports Telerik.Windows.Controls.TimeBar

Namespace WpfApplication.SamplesCS.Timeline
    Public Partial Class FeaturesSpecialSlots
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

    End Class
End Namespace

Namespace WpfApplication.SamplesCS.Timeline

    Public Class WeekendsGenerator
        Implements ITimeRangeGenerator
        Public Iterator Function GetRanges(visibleRange As SelectionRange(Of Date)) As IEnumerable(Of IPeriodSpan) Implements ITimeRangeGenerator.GetRanges
            Dim slotSpan = TimeSpan.FromDays(2)
            Dim differenceFirstVisible = DayOfWeek.Saturday - visibleRange.Start.DayOfWeek
            Dim day As Date = New DateTime(visibleRange.Start.Year, visibleRange.Start.Month, visibleRange.Start.Day)

            Dim current = day.AddDays(differenceFirstVisible)

            While current < visibleRange.End
                Yield New PeriodSpan(current, slotSpan)
                current += TimeSpan.FromDays(7)
            End While
        End Function
    End Class
    ' << radtimeline-features-special-slots-block_2-vb
End Namespace
