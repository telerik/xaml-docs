using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ScheduleView;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesAppointmentSelectionBehavior : Window
    {
        RadScheduleView scheduleView;
        public FeaturesAppointmentSelectionBehavior()
        {
            this.InitializeComponent();
            // >> radscheduleview-features-appointment-selection-behavior-block_2-cs
            this.scheduleView.AppointmentSelectionBehavior = new AppointmentSelectionBehavior() { IsSynchronizedWithCurrentItem = false };
            // << radscheduleview-features-appointment-selection-behavior-block_2-cs
        }

        // >> radscheduleview-features-appointment-selection-behavior-block_5-cs
        public class CustomAppointmentSelectionBehavior : AppointmentSelectionBehavior
        {
            protected override IEnumerable<IOccurrence> GetSelectedAppointments(AppointmentSelectionState state, IOccurrence target)
            {
                var result = base.GetSelectedAppointments(state, target);

                if (result.Skip(1).Any())
                {
                    var firstSelected = state.CurrentSelectedAppointments.First();
                    var firstSelectedAppointment = GetAppointment(firstSelected);
                    var firstSelectedResource = firstSelectedAppointment.Resources[0];

                    return result.Where(occ => GetAppointment(occ).Resources.Contains(firstSelectedResource));
                }
                return result;
            }

            private static IAppointment GetAppointment(IOccurrence occurence)
            {
                return occurence is IAppointment ? ((IAppointment)occurence) : ((Occurrence)occurence).Appointment;
            }
        }
        // << radscheduleview-features-appointment-selection-behavior-block_5-cs

    }
    // >> radscheduleview-features-appointment-selection-behavior-block_4-cs
    public class CustomAppointmentSelectionBehavior : AppointmentSelectionBehavior
    {
    }
    // << radscheduleview-features-appointment-selection-behavior-block_4-cs
}