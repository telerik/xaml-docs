using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using System;
using System.Linq;
using Telerik.Windows.Controls.ScheduleView;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesAppointmentsCustomAppointment : Window
    {
        public FeaturesAppointmentsCustomAppointment()
        {
            this.InitializeComponent();
        }

        // >> radscheduleview-features-appointments-custom-appointment-block_1-cs
        public class Task : Appointment
        {
            private bool isDone;
            public bool IsDone
            {
                get
                {
                    return this.Storage<Task>().isDone;
                }
                set
                {
                    var storage = this.Storage<Task>();
                    if (storage.isDone != value)
                    {
                        storage.isDone = value;
                        this.OnPropertyChanged(() => this.IsDone);
                    }
                }
            }
            public override IAppointment Copy()
            {
                var newAppointment = new Task();
                newAppointment.CopyFrom(this);
                return newAppointment;
            }
            public override void CopyFrom(IAppointment other)
            {
                var task = other as Task;
                if (task != null)
                {
                    this.IsDone = task.IsDone;
                }
                base.CopyFrom(other);
            }
        }
        // << radscheduleview-features-appointments-custom-appointment-block_1-cs

        RadScheduleView scheduleView;
        // >> radscheduleview-features-appointments-custom-appointment-block_3-cs
        public void SetAppointmentSource()
        {
            // "this.scheduleView" refers to the RadScheduleView instance that we are targetting
            this.scheduleView.AppointmentsSource = new TasksCollection();
        }

        public class TasksCollection : ObservableCollection<Task>
        {
            public TasksCollection()
            {
                DateTime today = DateTime.Today;
                foreach (Task t in Enumerable.Range(9, 14).Select(i =>
                   new Task
                   {
                       Start = today.AddMinutes(i * 60 + 15),
                       End = today.AddMinutes((i + 1) * 60),
                       Subject = string.Format("Task num. {0}", i),
                       IsDone = today.AddMinutes((i + 1) * 60) < DateTime.Now
                   }))
                {
                    this.Add(t);
                }
            }
        }
        // << radscheduleview-features-appointments-custom-appointment-block_3-cs

    }
}