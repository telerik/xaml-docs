using System;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ScheduleView;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class EndUserCapabilitiesCreateAppointment : Window
    {
        RadScheduleView radScheduleView;
        public EndUserCapabilitiesCreateAppointment()
        {
            this.InitializeComponent();
            // >> radscheduleview-end-user-capabilities-create-appointment-block_1-cs
            IAppointment appointment = this.radScheduleView.CreateNew();
            appointment.Start = DateTime.Now;
            appointment.End = DateTime.Now.AddHours(1);
            appointment.Subject = "New appointment";
            this.radScheduleView.Commit();
            // << radscheduleview-end-user-capabilities-create-appointment-block_1-cs
        }



    }
}