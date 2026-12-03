using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.ScheduleView;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesCommands : Window
    {
        public FeaturesCommands()
        {
            this.InitializeComponent();
        }

        private RadScheduleView ScheduleView = new RadScheduleView();
        private Appointment appointment = new Appointment();

        private void ExecuteCommands()
        {
            // >> radscheduleview-features-commands-block_1-cs
            RadScheduleViewCommands.CreateAppointment.Execute(null, ScheduleView);
            RadScheduleViewCommands.CreateAppointmentWithDialog.Execute(null, ScheduleView);
            // << radscheduleview-features-commands-block_1-cs

            // >> radscheduleview-features-commands-block_2-cs
            RadScheduleViewCommands.CreateInlineAppointment.Execute(null, ScheduleView);
            // << radscheduleview-features-commands-block_2-cs

            // >> radscheduleview-features-commands-block_3-cs
            RadScheduleViewCommands.EditAppointment.Execute(null, ScheduleView);
            // << radscheduleview-features-commands-block_3-cs

            // >> radscheduleview-features-commands-block_4-cs
            RadScheduleViewCommands.DeleteAppointment.Execute(null, ScheduleView);
            // << radscheduleview-features-commands-block_4-cs

            // >> radscheduleview-features-commands-block_5-cs
            RadScheduleViewCommands.SetDayViewMode.Execute(null, ScheduleView);
            // << radscheduleview-features-commands-block_5-cs

            // >> radscheduleview-features-commands-block_6-cs
            RadScheduleViewCommands.SetWeekViewMode.Execute(null, ScheduleView);
            // << radscheduleview-features-commands-block_6-cs

            // >> radscheduleview-features-commands-block_7-cs
            RadScheduleViewCommands.SetMonthViewMode.Execute(null, ScheduleView);
            // << radscheduleview-features-commands-block_7-cs

            // >> radscheduleview-features-commands-block_8-cs
            RadScheduleViewCommands.SetTimelineViewMode.Execute(null, ScheduleView);
            // << radscheduleview-features-commands-block_8-cs

            // >> radscheduleview-features-commands-block_9-cs
            RadScheduleViewCommands.IncreaseVisibleDateLarge.Execute(null, ScheduleView);
            RadScheduleViewCommands.DecreaseVisibleDateLarge.Execute(null, ScheduleView);
            // << radscheduleview-features-commands-block_9-cs

            // >> radscheduleview-features-commands-block_10-cs
            RadScheduleViewCommands.GoToPreviousAppointment.Execute(null, ScheduleView);
            RadScheduleViewCommands.GoToNextAppointment.Execute(null, ScheduleView);
            // << radscheduleview-features-commands-block_10-cs

            // >> radscheduleview-features-commands-block_11-cs
            RadScheduleViewCommands.SetToday.Execute(null, ScheduleView);
            // << radscheduleview-features-commands-block_11-cs

            // >> radscheduleview-features-commands-block_12-cs
            RadScheduleViewCommands.CommitEditAppointment.Execute(appointment, ScheduleView);
            // << radscheduleview-features-commands-block_12-cs

            // >> radscheduleview-features-commands-block_13-cs
            RadScheduleViewCommands.BeginEditAppointment.Execute(appointment, ScheduleView);
            // << radscheduleview-features-commands-block_13-cs

            // >> radscheduleview-features-commands-block_14-cs
            RadScheduleViewCommands.BeginInlineEditing.Execute(appointment, ScheduleView);
            // << radscheduleview-features-commands-block_14-cs

            // >> radscheduleview-features-commands-block_15-cs
            RadScheduleViewCommands.CancelEditAppointment.Execute(appointment, ScheduleView);
            // << radscheduleview-features-commands-block_15-cs
        }

    }
}