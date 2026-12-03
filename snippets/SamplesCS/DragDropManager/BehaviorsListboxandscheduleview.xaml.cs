using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ScheduleView;
using Telerik.Windows.DragDrop.Behaviors;

namespace WpfApplication.SamplesCS.DragDropManagerCode
{
    public partial class BehaviorsListboxandscheduleview : Window
    {
        public BehaviorsListboxandscheduleview()
        {
            this.InitializeComponent();
        }
    }
    // >> dragdropmanager-behaviors-listboxandscheduleview-block_1-cs
    public class ScheduleViewToAppointmentConverter : DataConverter
    {
        public override string[] GetConvertToFormats()
        {
            return new string[] { typeof(ScheduleViewDragDropPayload).FullName };
        }

        public override object ConvertTo(object data, string format)
        {

            if (format == typeof(ScheduleViewDragDropPayload).FullName && DataObjectHelper.GetDataPresent(data, typeof(Appointment), false))
            {
                var appointments = (IEnumerable)DataObjectHelper.GetData(data, typeof(Appointment), false);
                if (appointments != null)
                {
                    return new ScheduleViewDragDropPayload(null, appointments.OfType<IOccurrence>().ToList());
                }
            }
            return null;
        }
    }
    // << dragdropmanager-behaviors-listboxandscheduleview-block_1-cs

    // >> dragdropmanager-behaviors-listboxandscheduleview-block_2-cs
    public class CustomScheduleViewDragDropBehavior : ScheduleViewDragDropBehavior
    {
        public override IEnumerable<IOccurrence> ConvertDraggedData(object data)
        {
            if (DataObjectHelper.GetDataPresent(data, typeof(Appointment), false))
            {
                var appointments = DataObjectHelper.GetData(data, typeof(Appointment), true) as IEnumerable;
                if (appointments != null)
                {
                    return appointments.OfType<IOccurrence>();
                }
            }

            return base.ConvertDraggedData(data);
        }
    }
    // << dragdropmanager-behaviors-listboxandscheduleview-block_2-cs
}