Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Globalization
Imports Telerik.Windows.Controls.ScheduleView

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesViewdefinitionsConfigureVisiblerange
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radscheduleview-features-viewdefinitions-configure-visiblerange-block_1-vb
        Protected Overridable Function GetVisibleRangeStart(currentDate As Date, culture As CultureInfo, firstDayOfWeek As DayOfWeek?) As Date
            Return Date.Now
        End Function

        Protected Overridable Function GetVisibleRangeEnd(currentDate As Date, culture As CultureInfo, firstDayOfWeek As DayOfWeek?) As Date
            Return Date.Now
        End Function
        ' << radscheduleview-features-viewdefinitions-configure-visiblerange-block_1-vb
    End Class

    ' >> radscheduleview-features-viewdefinitions-configure-visiblerange-block_2-vb
    Public Class CustomMonthViewDefinition
        Inherits MonthViewDefinition
        Protected Overrides Function GetVisibleRangeStart(currentDate As Date, culture As CultureInfo, firstDayOfWeek As DayOfWeek?) As Date
            Return CalendarHelper.GetFirstDayOfWeek(currentDate, firstDayOfWeek.Value)
        End Function
    End Class
    ' << radscheduleview-features-viewdefinitions-configure-visiblerange-block_2-vb

End Namespace
