Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.ScheduleView

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesCommands
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ScheduleView As RadScheduleView = New RadScheduleView()
        Private appointment As Appointment = New Appointment()

        Private Sub ExecuteCommands()
            ' >> radscheduleview-features-commands-block_1-vb
            RadScheduleViewCommands.CreateAppointment.Execute(Nothing, ScheduleView)
            RadScheduleViewCommands.CreateAppointmentWithDialog.Execute(Nothing, ScheduleView)
            ' << radscheduleview-features-commands-block_1-vb

            ' >> radscheduleview-features-commands-block_2-vb
            RadScheduleViewCommands.CreateInlineAppointment.Execute(Nothing, ScheduleView)
            ' << radscheduleview-features-commands-block_2-vb

            ' >> radscheduleview-features-commands-block_3-vb
            RadScheduleViewCommands.EditAppointment.Execute(Nothing, ScheduleView)
            ' << radscheduleview-features-commands-block_3-vb

            ' >> radscheduleview-features-commands-block_4-vb
            RadScheduleViewCommands.DeleteAppointment.Execute(Nothing, ScheduleView)
            ' << radscheduleview-features-commands-block_4-vb

            ' >> radscheduleview-features-commands-block_5-vb
            RadScheduleViewCommands.SetDayViewMode.Execute(Nothing, ScheduleView)
            ' << radscheduleview-features-commands-block_5-vb

            ' >> radscheduleview-features-commands-block_6-vb
            RadScheduleViewCommands.SetWeekViewMode.Execute(Nothing, ScheduleView)
            ' << radscheduleview-features-commands-block_6-vb

            ' >> radscheduleview-features-commands-block_7-vb
            RadScheduleViewCommands.SetMonthViewMode.Execute(Nothing, ScheduleView)
            ' << radscheduleview-features-commands-block_7-vb

            ' >> radscheduleview-features-commands-block_8-vb
            RadScheduleViewCommands.SetTimelineViewMode.Execute(Nothing, ScheduleView)
            ' << radscheduleview-features-commands-block_8-vb

            ' >> radscheduleview-features-commands-block_9-vb
            RadScheduleViewCommands.IncreaseVisibleDateLarge.Execute(Nothing, ScheduleView)
            RadScheduleViewCommands.DecreaseVisibleDateLarge.Execute(Nothing, ScheduleView)
            ' << radscheduleview-features-commands-block_9-vb

            ' >> radscheduleview-features-commands-block_10-vb
            RadScheduleViewCommands.GoToPreviousAppointment.Execute(Nothing, ScheduleView)
            RadScheduleViewCommands.GoToNextAppointment.Execute(Nothing, ScheduleView)
            ' << radscheduleview-features-commands-block_10-vb

            ' >> radscheduleview-features-commands-block_11-vb
            RadScheduleViewCommands.SetToday.Execute(Nothing, ScheduleView)
            ' << radscheduleview-features-commands-block_11-vb

            ' >> radscheduleview-features-commands-block_12-vb
            RadScheduleViewCommands.CommitEditAppointment.Execute(appointment, ScheduleView)
            ' << radscheduleview-features-commands-block_12-vb

            ' >> radscheduleview-features-commands-block_13-vb
            RadScheduleViewCommands.BeginEditAppointment.Execute(appointment, ScheduleView)
            ' << radscheduleview-features-commands-block_13-vb

            ' >> radscheduleview-features-commands-block_14-vb
            RadScheduleViewCommands.BeginInlineEditing.Execute(appointment, ScheduleView)
            ' << radscheduleview-features-commands-block_14-vb

            ' >> radscheduleview-features-commands-block_15-vb
            RadScheduleViewCommands.CancelEditAppointment.Execute(appointment, ScheduleView)
            ' << radscheduleview-features-commands-block_15-vb
        End Sub

    End Class
End Namespace
