using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ScheduleView;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class EndUserCapabilitiesEditAppointment : Window
    {
        RadScheduleView radScheduleView;
        public EndUserCapabilitiesEditAppointment()
        {
            this.InitializeComponent();
            Appointment appointment = new Appointment();
            // >> radscheduleview-end-user-capabilities-edit-appointment-block_1-cs
            if (this.radScheduleView.BeginEdit(appointment))
            {
                appointment.Subject = "New Subject";
                this.radScheduleView.Commit();
            }
            // << radscheduleview-end-user-capabilities-edit-appointment-block_1-cs
        }



    }
}