Imports Telerik.Windows.Controls
Imports System.Windows
Imports System

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesViewdefinitionsSpecificproperties
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private weekDefinition As WeekViewDefinition = New WeekViewDefinition()
        Private timelineDefinition As TimelineViewDefinition = New TimelineViewDefinition()

        Private Sub ConfigureViewDefinitions()
            ' >> radscheduleview-features-viewdefinitions-specificproperties-block_2-vb
            weekDefinition.ShowWeekGroupHeaders = True
            weekDefinition.WeekGroupHeaderStringFormat = "Week number {0}, {1:D}"
            ' << radscheduleview-features-viewdefinitions-specificproperties-block_2-vb

            ' >> radscheduleview-features-viewdefinitions-specificproperties-block_6-vb
            timelineDefinition.DayStartTime = New TimeSpan(13, 00, 0)
            timelineDefinition.DayEndTime = New TimeSpan(14, 30, 0)
            timelineDefinition.ApplyStartEndTimeToEachDay = True
            ' << radscheduleview-features-viewdefinitions-specificproperties-block_6-vb
        End Sub

    End Class
End Namespace
