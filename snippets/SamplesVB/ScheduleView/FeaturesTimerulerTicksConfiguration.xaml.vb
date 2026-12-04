Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.ScheduleView

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesTimerulerTicksConfiguration
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ScheduleView As RadScheduleView = New RadScheduleView()

        Private Sub ConfigureTicks()
            ' >> radscheduleview-features-timeruler-ticks-configuration-block_3-vb
            Dim dayView = New DayViewDefinition() With {
    .MinorTickLength = New FixedTickProvider(New DateTimeInterval(5, 0, 0, 0, 0)),
    .MajorTickLength = New FixedTickProvider(New DateTimeInterval(0, 1, 0, 0, 0))
}
            ScheduleView.ViewDefinitions.Add(dayView)


            Dim timelineView = New TimelineViewDefinition() With {
    .MinorTickLength = New FixedTickProvider(New DateTimeInterval(1, 0)),
    .MajorTickLength = New FixedTickProvider(New DateTimeInterval(2, 0)),
    .GroupTickLength = New FixedTickProvider(New DateTimeInterval(0, 0, 1))
}
            ScheduleView.ViewDefinitions.Add(timelineView)
            ' << radscheduleview-features-timeruler-ticks-configuration-block_3-vb
        End Sub

    End Class
End Namespace
