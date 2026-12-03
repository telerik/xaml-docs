using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.ScheduleView;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class StylesAndTemplatesAppointmentTemplate : Window
    {
        public StylesAndTemplatesAppointmentTemplate()
        {
            this.InitializeComponent();
        }

        // >> radscheduleview-styles-and-templates-appointment-template-block_1-cs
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

        }
        // << radscheduleview-styles-and-templates-appointment-template-block_1-cs



    }
    // >> radscheduleview-styles-and-templates-appointment-template-block_4-cs
    public class CustomAppointmentTemplateSelector : Telerik.Windows.Controls.ScheduleViewDataTemplateSelector
    {
        public DataTemplate DayAppointmentTemplate { get; set; }
        public DataTemplate DefaultAppointmentTemplate { get; set; }


        public override DataTemplate SelectTemplate(object item, DependencyObject container, Telerik.Windows.Controls.ViewDefinitionBase activeViewDefinition)
        {
            if (activeViewDefinition is WeekViewDefinition)
                return this.DefaultAppointmentTemplate;

            if (activeViewDefinition is DayViewDefinition)
                return this.DayAppointmentTemplate;

            return base.SelectTemplate(item, container, activeViewDefinition);
        }
    }
    // << radscheduleview-styles-and-templates-appointment-template-block_4-cs
}