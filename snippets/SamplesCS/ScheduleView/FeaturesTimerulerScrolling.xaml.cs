using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.ScheduleView;
using System;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesTimerulerScrolling : Window
    {
        public FeaturesTimerulerScrolling()
        {
            this.InitializeComponent();
        }

        class WrapperClass6666
        {
            RadScheduleView ScheduleView;
            private Appointment meetingApp = new Appointment();

            private void ConfigureScrolling()
            {
                // >> radscheduleview-features-timeruler-scrolling-block_2-cs
                ScheduleView.FirstVisibleTime = TimeSpan.FromHours(8);
                // << radscheduleview-features-timeruler-scrolling-block_2-cs

                // >> radscheduleview-features-timeruler-scrolling-block_3-cs
                ScheduleView.ScrollIntoView(meetingApp);
                // << radscheduleview-features-timeruler-scrolling-block_3-cs

                // >> radscheduleview-features-timeruler-scrolling-block_4-cs
                ScheduleView.ScrollIntoView(meetingApp, true);
                // << radscheduleview-features-timeruler-scrolling-block_4-cs

                // >> radscheduleview-features-timeruler-scrolling-block_5-cs
                ScheduleView.ScrollTimeRuler(TimeSpan.FromHours(10), true);
                // << radscheduleview-features-timeruler-scrolling-block_5-cs
            }
        }


    }
}