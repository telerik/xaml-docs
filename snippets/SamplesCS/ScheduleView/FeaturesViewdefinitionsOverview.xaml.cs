using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesViewdefinitionsOverview : Window
    {
        public FeaturesViewdefinitionsOverview()
        {
            this.InitializeComponent();
        }

        private RadScheduleView scheduleView = new RadScheduleView();

        private void ConfigureViewDefinitions()
        {
            // >> radscheduleview-features-viewdefinitions-overview-block_2-cs
            MonthViewDefinition monthDefintion = new MonthViewDefinition();
            DayViewDefinition dayDefintion = new DayViewDefinition();
            WeekViewDefinition weekDefinition = new WeekViewDefinition();
            TimelineViewDefinition timelineDefinition = new TimelineViewDefinition();
            AgendaViewDefinition agendaViewDefinition = new AgendaViewDefinition();
            this.scheduleView.ViewDefinitions.Add(monthDefintion);
            this.scheduleView.ViewDefinitions.Add(dayDefintion);
            this.scheduleView.ViewDefinitions.Add(timelineDefinition);
            this.scheduleView.ViewDefinitions.Add(weekDefinition);
            this.scheduleView.ViewDefinitions.Add(agendaViewDefinition);
            // << radscheduleview-features-viewdefinitions-overview-block_2-cs
        }

    }
}