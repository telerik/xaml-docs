Imports Telerik.Windows.Controls
Imports System.Windows
Imports System

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesViewdefinitionsCustomviewdefinition
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        Friend Class MyCustomGroup
            Inherits DayViewDefinition
            ' >> radscheduleview-features-viewdefinitions-customviewdefinition-block_4-vb
            Protected Overrides ReadOnly Property DateGroupDescription As DateGroupDescription
                Get
                    Return New MyGroupDescription()
                End Get
            End Property
            ' << radscheduleview-features-viewdefinitions-customviewdefinition-block_4-vb

            ' >> radscheduleview-features-viewdefinitions-customviewdefinition-block_6-vb
            Protected Overrides Function FormatGroupHeaderName(formatInfo As IFormatProvider, groupName As Object) As String
                Dim [date] = CDate(groupName)
                Return String.Format("{0} {1}", [date].DayOfWeek, [date].Day)
            End Function
            ' << radscheduleview-features-viewdefinitions-customviewdefinition-block_6-vb

            ' >> radscheduleview-features-viewdefinitions-customviewdefinition-block_8-vb
            Protected Overrides Function FormatVisibleRangeText(formatInfo As IFormatProvider, rangeStart As Date, rangeEnd As Date, currentDate As Date) As String
                Return String.Format("Start: {0}.{1}, End: {2}.{3}", rangeStart.Day, rangeStart.Month, rangeEnd.Day, rangeEnd.Month)
            End Function
            ' << radscheduleview-features-viewdefinitions-customviewdefinition-block_8-vb

            ' >> radscheduleview-features-viewdefinitions-customviewdefinition-block_10-vb
            Protected Overrides Function GetShowWeekGroupHeaders() As Boolean
                Return True
            End Function
            ' << radscheduleview-features-viewdefinitions-customviewdefinition-block_10-vb

            ' >> radscheduleview-features-viewdefinitions-customviewdefinition-block_11-vb
            Protected Overrides Function GetVisibleRangeStart(dateTime As Date, culture As CultureInfo, firstDayOfWeek As DayOfWeek?) As Date
                Return dateTime
            End Function

            Protected Overrides Function GetVisibleRangeEnd(dateTime As Date, culture As CultureInfo, firstDayOfWeek As DayOfWeek?) As Date
                Return dateTime.AddDays(5)
            End Function
            ' << radscheduleview-features-viewdefinitions-customviewdefinition-block_11-vb
        End Class




    End Class
    ' >> radscheduleview-features-viewdefinitions-customviewdefinition-block_2-vb
    Friend Class MyGroupDescription
        Inherits DateGroupDescription
        Public Overrides ReadOnly Property GroupLength As TimeSpan
            Get
                Return TimeSpan.FromDays(2)
            End Get
        End Property
    End Class
    ' << radscheduleview-features-viewdefinitions-customviewdefinition-block_2-vb
End Namespace
