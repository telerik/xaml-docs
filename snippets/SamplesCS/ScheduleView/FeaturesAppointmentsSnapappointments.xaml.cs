using System;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ScheduleView;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesAppointmentsSnapappointments : Window
    {
        public FeaturesAppointmentsSnapappointments()
        {
            this.InitializeComponent();
        }

        // >> radscheduleview-features-appointments-snapappointments-block_3-cs
        public class CustomSnapBehavior : Telerik.Windows.Controls.ScheduleView.SnapBehavior
        // >> radscheduleview-features-appointments-snapappointments-block_4-cs
        {
            public override DateTime SnapEnd(SnapData snapData, DateTime timeToSnap)
            {
                throw new NotImplementedException();
            }

            public override DateTime SnapStart(SnapData snapData, DateTime timeToSnap)
            {
                throw new NotImplementedException();
            }

            protected override Freezable CreateInstanceCore()
            {
                throw new NotImplementedException();
            }
        }
        // << radscheduleview-features-appointments-snapappointments-block_3-cs



    }

    public class CustomSnapBehavior : Telerik.Windows.Controls.ScheduleView.SnapBehavior
    {

        public override DateTime SnapEnd(SnapData snapData, DateTime timeToSnap)
        {
            if (timeToSnap >= snapData.OriginalData.End)
            {
                return SnapToTimeSpan(TimeSpan.FromMinutes(5), timeToSnap, true);
            }
            else
            {
                return SnapToTimeSpan(TimeSpan.FromMinutes(5), timeToSnap, false);
            }
        }

        public override DateTime SnapStart(SnapData snapData, DateTime timeToSnap)
        {
            if (timeToSnap >= snapData.OriginalData.End)
            {
                return SnapToTimeSpan(TimeSpan.FromMinutes(5), timeToSnap, true);
            }
            else
            {
                return SnapToTimeSpan(TimeSpan.FromMinutes(5), timeToSnap, false);
            }
        }

        public static DateTime SnapToTimeSpan(TimeSpan timeSpan, DateTime timeToSnap, bool roundToBiggestNumber)
        {
            var difference = timeToSnap.Ticks % timeSpan.Ticks;
            if (roundToBiggestNumber)
            {
                return timeToSnap.AddTicks(timeSpan.Ticks - difference);
            }

            return timeToSnap.AddTicks(-difference);
        }

        protected override Freezable CreateInstanceCore()
        {
            return new CustomSnapBehavior();
        }
    }
    // << radscheduleview-features-appointments-snapappointments-block_4-cs
}