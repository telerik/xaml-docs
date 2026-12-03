using System;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ScheduleView;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class HowtoGetResourceFromClickedSlot : Window
    {
        public HowtoGetResourceFromClickedSlot()
        {
            this.InitializeComponent();
        }



    }
    // >> radscheduleview-howto-get-resource-from-clicked-slot-block_3-cs
    public class ClickedElementToResourceNameConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value is Appointment)
            {
                var appointment = value as Appointment;

                return "The Resource for this Appointment is: " + appointment.Resources.First();

            }
            else if (value is Slot)
            {
                var slot = value as Slot;

                return "The Resource for this Slot is: " + slot.Resources.First();
            }

            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return value;
        }
    }
    // << radscheduleview-howto-get-resource-from-clicked-slot-block_3-cs
}