using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.ScheduleView;
using System;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class HowtoSetCustomAppointmentHeight : Window
    {
        public HowtoSetCustomAppointmentHeight()
        {
            this.InitializeComponent();
        }
    }
}

namespace WpfApplication.SamplesCS.ScheduleView.HowtoSetCustomAppointmentHeightNS
{
    // >> radscheduleview-howto-set-custom-appointment-height-block_2-cs
    public class AppointmentStyleSelector : OrientedAppointmentItemStyleSelector
    {
        public Style SmallAppointmentStyle { get; set; }
        public Style RegularAppointmentStyle { get; set; }
        public Style BigAppointmentStyle { get; set; }

        public override Style SelectStyle(object item, DependencyObject container, ViewDefinitionBase activeViewDefinition)
        {
            var appointment = item as Appointment;

            if (appointment != null)
            {
                if (appointment.Duration() <= new TimeSpan(1, 0, 0))
                {
                    return this.SmallAppointmentStyle;
                }
                else if (appointment.Duration() <= new TimeSpan(2, 0, 0))
                {
                    return this.RegularAppointmentStyle;
                }
                else if (appointment.Duration() > new TimeSpan(2, 0, 0))
                {
                    return this.BigAppointmentStyle;
                }
            }

            return base.SelectStyle(item, container, activeViewDefinition);
        }
    }
    // << radscheduleview-howto-set-custom-appointment-height-block_2-cs

}