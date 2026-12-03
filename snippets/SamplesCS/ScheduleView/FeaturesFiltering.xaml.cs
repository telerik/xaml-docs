using Telerik.Windows.Controls;
using System.Windows;
using System;
using Telerik.Windows.Controls.ScheduleView;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesFiltering : Window
    {
        public FeaturesFiltering()
        {
            this.InitializeComponent();
        }

        // >> radscheduleview-features-filtering-block_1-cs
        public Predicate<IAppointment> AppointmentsFilter
        {
            get { return Filter; }
        }

        public bool Filter(IAppointment appointment)
        {
            var app = appointment as Appointment;
            return app != null && TodaysAppointments(app);
        }

        public bool TodaysAppointments(Appointment app)
        {
            return app != null && app.Start.Date == DateTime.Today;
        }
        // << radscheduleview-features-filtering-block_1-cs

        // >> radscheduleview-features-filtering-block_3-cs
        public Predicate<IOccurrence> OccurenceFilter
        {
            get { return Filter; }
        }

        public bool Filter(IOccurrence occurance)
        {
            var occ = occurance as Occurrence;
            return occ != null && IsOccurenceShort(occ);
        }

        public bool IsOccurenceShort(Occurrence occ)
        {
            return (occ.End - occ.Start) <= TimeSpan.FromHours(1);
        }
        // << radscheduleview-features-filtering-block_3-cs

    }
}