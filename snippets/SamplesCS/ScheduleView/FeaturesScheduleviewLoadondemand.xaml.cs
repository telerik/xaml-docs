using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls.ScheduleView;
using System;
using System.Linq;
using System.Windows.Input;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesScheduleviewLoadondemand : Window
    {
        public FeaturesScheduleviewLoadondemand()
        {
            this.InitializeComponent();
        }

        // >> radscheduleview-features-scheduleview-loadondemand-block_1-cs
        private void ScheduleView_Loaded(object sender, RoutedEventArgs e)
        {
            this.scheduleView.AppointmentsSource = this.GenerateAppointmentsForRange(new DateSpan(DateTime.Now, DateTime.Now.AddDays(2)));
            this.scheduleView.VisibleRangeChanged += ScheduleView_VisibleRangeChanged;
        }

        private void ScheduleView_VisibleRangeChanged(object sender, EventArgs e)
        {
            var scheduleView = sender as RadScheduleView;
            var range = scheduleView.VisibleRange;
            scheduleView.AppointmentsSource = this.GenerateAppointmentsForRange(range);
        }

        private ObservableCollection<Appointment> GenerateAppointmentsForRange(IDateSpan dateSpan)
        {
            ObservableCollection<Appointment> newSource = new ObservableCollection<Appointment>();

            newSource.AddRange(
                from i in Enumerable.Range(0, (dateSpan.End - dateSpan.Start).Days * 24)
                select new Appointment()
                {
                    Subject = "Appointment" + i + " " + dateSpan.Start.AddHours(i).ToShortDateString(),
                    Start = dateSpan.Start.AddHours(i),
                    End = dateSpan.Start.AddHours(i + 1),
                });

            return newSource;
        }
        // << radscheduleview-features-scheduleview-loadondemand-block_1-cs

        // >> radscheduleview-features-scheduleview-loadondemand-block_3-cs
        public class ViewModel : ViewModelBase
        {
            private ICommand visibleRangeChanged;
            private ObservableCollection<Appointment> appointments;

            public ViewModel()
            {
                this.Appointments = this.GenerateAppointmentsForRange(new DateSpan(DateTime.Now, DateTime.Now.AddDays(2)));
                this.VisibleRangeChanged = new DelegateCommand(this.OnVisibleRangeExecuted, this.OnVisibleRangeCanExecute);
            }

            public ObservableCollection<Appointment> Appointments
            {
                get
                {
                    return this.appointments;
                }
                private set
                {
                    this.appointments = value;
                    this.OnPropertyChanged("Appointments");
                }
            }

            public ICommand VisibleRangeChanged
            {
                get
                {
                    return this.visibleRangeChanged;
                }
                set
                {
                    this.visibleRangeChanged = value;
                }
            }

            private void OnVisibleRangeExecuted(object param)
            {
                // The param is bound to the VisibleRange property in XAML
                this.GenerateAppointments(param as IDateSpan);
            }

            private bool OnVisibleRangeCanExecute(object param)
            {
                return param != null;
            }

            private void GenerateAppointments(IDateSpan dateSpan)
            {
                ObservableCollection<Appointment> newSource = new ObservableCollection<Appointment>();

                newSource.AddRange(
                    from i in Enumerable.Range(0, (dateSpan.End - dateSpan.Start).Days * 24)
                    select new Appointment()
                    {
                        Subject = "Appointment" + i + " " + dateSpan.Start.AddHours(i).ToShortDateString(),
                        Start = dateSpan.Start.AddHours(i),
                        End = dateSpan.Start.AddHours(i + 1),
                    });

                this.Appointments = newSource;
            }
            private ObservableCollection<Appointment> GenerateAppointmentsForRange(IDateSpan dateSpan)
            {
                ObservableCollection<Appointment> newSource = new ObservableCollection<Appointment>();
                //Custom code

                return newSource;
            }
        }
        // << radscheduleview-features-scheduleview-loadondemand-block_3-cs

    }
}