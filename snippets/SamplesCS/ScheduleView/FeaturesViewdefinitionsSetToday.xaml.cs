using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesViewdefinitionsSetToday : Window
    {
        public FeaturesViewdefinitionsSetToday()
        {
            this.InitializeComponent();
        }

        private RadScheduleView scheduleView = new RadScheduleView();

        private void SetToday()
        {
            // >> radscheduleview-features-viewdefinitions-set-today-block_2-cs
            RadScheduleViewCommands.SetToday.Execute(null, scheduleView);
            // << radscheduleview-features-viewdefinitions-set-today-block_2-cs
        }

    }
}