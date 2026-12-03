using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.ScheduleView;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesTimerulerTicksConfiguration : Window
    {
        public FeaturesTimerulerTicksConfiguration()
        {
            this.InitializeComponent();
        }

        private RadScheduleView ScheduleView = new RadScheduleView();

        private void ConfigureTicks()
        {
            // >> radscheduleview-features-timeruler-ticks-configuration-block_3-cs
            var dayView = new DayViewDefinition()
            {
                MinorTickLength = new FixedTickProvider(new DateTimeInterval(5, 0, 0, 0, 0)),
                MajorTickLength = new FixedTickProvider(new DateTimeInterval(0, 1, 0, 0, 0))
            };
            this.ScheduleView.ViewDefinitions.Add(dayView);


            var timelineView = new TimelineViewDefinition()
            {
                MinorTickLength = new FixedTickProvider(new DateTimeInterval(1, 0)),
                MajorTickLength = new FixedTickProvider(new DateTimeInterval(2, 0)),
                GroupTickLength = new FixedTickProvider(new DateTimeInterval(0, 0, 1))
            };
            this.ScheduleView.ViewDefinitions.Add(timelineView);
            // << radscheduleview-features-timeruler-ticks-configuration-block_3-cs
        }

    }
}