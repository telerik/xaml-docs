Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesViewdefinitionsOverview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private scheduleView As RadScheduleView = New RadScheduleView()

        Private Sub ConfigureViewDefinitions()
            ' >> radscheduleview-features-viewdefinitions-overview-block_2-vb
            Dim monthDefintion As MonthViewDefinition = New MonthViewDefinition()
            Dim dayDefintion As DayViewDefinition = New DayViewDefinition()
            Dim weekDefinition As WeekViewDefinition = New WeekViewDefinition()
            Dim timelineDefinition As TimelineViewDefinition = New TimelineViewDefinition()
            Dim agendaViewDefinition As AgendaViewDefinition = New AgendaViewDefinition()
            scheduleView.ViewDefinitions.Add(monthDefintion)
            scheduleView.ViewDefinitions.Add(dayDefintion)
            scheduleView.ViewDefinitions.Add(timelineDefinition)
            scheduleView.ViewDefinitions.Add(weekDefinition)
            scheduleView.ViewDefinitions.Add(agendaViewDefinition)
            ' << radscheduleview-features-viewdefinitions-overview-block_2-vb
        End Sub

    End Class
End Namespace
