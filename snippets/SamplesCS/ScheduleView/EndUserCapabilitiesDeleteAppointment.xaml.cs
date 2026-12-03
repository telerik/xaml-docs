using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ScheduleView;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class EndUserCapabilitiesDeleteAppointment : Window
    {
        Appointment appointment;
        RadScheduleView radScheduleView;
        public EndUserCapabilitiesDeleteAppointment()
        {
            this.InitializeComponent();
            // >> radscheduleview-end-user-capabilities-delete-appointment-block_1-cs
            this.radScheduleView.Remove(appointment);
            // << radscheduleview-end-user-capabilities-delete-appointment-block_1-cs
        }



    }
}