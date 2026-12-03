Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.ScheduleView
Imports System

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesTimerulerScrolling
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Friend Class WrapperClass6666
            Private ScheduleView As RadScheduleView
            Private meetingApp As Appointment = New Appointment()

            Private Sub ConfigureScrolling()
                ' >> radscheduleview-features-timeruler-scrolling-block_2-vb
                ScheduleView.FirstVisibleTime = TimeSpan.FromHours(8)
                ' << radscheduleview-features-timeruler-scrolling-block_2-vb

                ' >> radscheduleview-features-timeruler-scrolling-block_3-vb
                ScheduleView.ScrollIntoView(meetingApp)
                ' << radscheduleview-features-timeruler-scrolling-block_3-vb

                ' >> radscheduleview-features-timeruler-scrolling-block_4-vb
                ScheduleView.ScrollIntoView(meetingApp, True)
                ' << radscheduleview-features-timeruler-scrolling-block_4-vb

                ' >> radscheduleview-features-timeruler-scrolling-block_5-vb
                ScheduleView.ScrollTimeRuler(TimeSpan.FromHours(10), True)
                ' << radscheduleview-features-timeruler-scrolling-block_5-vb
            End Sub
        End Class


    End Class
End Namespace
