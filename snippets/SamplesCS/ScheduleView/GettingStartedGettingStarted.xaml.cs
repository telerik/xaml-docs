using Telerik.Windows.Controls;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using Telerik.Windows.Controls.ScheduleView;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class GettingStartedGettingStarted : Window
    {
        public GettingStartedGettingStarted()
        {
            this.InitializeComponent();
        }
    }
    // >> radscheduleview-getting-started-getting-started-block_2-cs
    public class MyViewModel
    {
        private ObservableCollection<Appointment> appointments;

        public ObservableCollection<Appointment> Appointments
        {
            get
            {
                if (this.appointments == null)
                {
                    this.appointments = this.CreateAppointments();
                }
                return this.appointments;
            }
        }

        private ObservableCollection<Appointment> CreateAppointments()
        {
            ObservableCollection<Appointment> apps = new ObservableCollection<Appointment>();

            var app1 = new Appointment()
            {
                Subject = "Front-End Meeting",
                Start = DateTime.Today.AddHours(9),
                End = DateTime.Today.AddHours(10)
            };
            apps.Add(app1);

            var app2 = new Appointment()
            {
                Subject = "Planning Meeting",
                Start = DateTime.Today.AddHours(11),
                End = DateTime.Today.AddHours(12)
            };
            apps.Add(app2);

            return apps;
        }
    }
    // << radscheduleview-getting-started-getting-started-block_2-cs
}