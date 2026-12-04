using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using Telerik.Windows.Controls.ScheduleView;
using System.Linq;
using System.Windows.Media;
using System;
using System.Collections;
using System.Windows.Input;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesDraganddrop : Window
    {
        public FeaturesDraganddrop()
        {
            this.InitializeComponent();
        }
    }
    class CustomDragDropBehavior : ScheduleViewDragDropBehavior
    {



        // >> radscheduleview-features-draganddrop-block_1-cs
        public override bool CanDrop(DragDropState state)
        {
            if (state.IsControlPressed)
            {
                return false;
            }

            return base.CanDrop(state);
        }
        // << radscheduleview-features-draganddrop-block_1-cs

        // >> radscheduleview-features-draganddrop-block_2-cs
        public override bool CanStartDrag(DragDropState state)
        {
            if (state.DraggedAppointments.Count() > 2)
            {
                return false;
            }

            return base.CanStartDrag(state);
        }
        // << radscheduleview-features-draganddrop-block_2-cs

        // >> radscheduleview-features-draganddrop-block_3-cs
        public override void Drop(DragDropState state)
        {
            var appointment = state.Appointment as Appointment;

            if (appointment.Category == null)
            {
                appointment.Category = new Category("Green Category", Brushes.Green);
            }

            base.Drop(state);
        }
        // << radscheduleview-features-draganddrop-block_3-cs

        // >> radscheduleview-features-draganddrop-block_4-cs
        public override bool CanResize(DragDropState state)
        {
            var destinationSlot = state.DestinationSlots.First() as Slot;
            var duration = destinationSlot.End - destinationSlot.Start;

            if (duration <= new TimeSpan(0, 30, 0) || duration > new TimeSpan(2, 0, 0))
            {
                return false;
            }

            return base.CanResize(state);
        }
        // << radscheduleview-features-draganddrop-block_4-cs

        // >> radscheduleview-features-draganddrop-block_5-cs
        public override bool CanStartResize(DragDropState state)
        {
            var appointment = state.Appointment as Appointment;

            if (appointment.TimeMarker != null && appointment.TimeMarker.Equals(TimeMarker.Busy))
            {
                return false;
            }

            return base.CanStartResize(state);
        }
        // << radscheduleview-features-draganddrop-block_5-cs

        // >> radscheduleview-features-draganddrop-block_6-cs
        public override void Resize(DragDropState state)
        {
            var appointment = state.Appointment as Appointment;
            var destinationSlot = state.DestinationSlots.First() as Slot;
            var duration = destinationSlot.End - destinationSlot.Start;
            appointment.Subject = "New duration: " + duration.ToString("h\\:mm\\:ss");
            base.Resize(state);
        }
        // << radscheduleview-features-draganddrop-block_6-cs

        // >> radscheduleview-features-draganddrop-block_7-cs
        public override IEnumerable<IOccurrence> ConvertDraggedData(object data)
        {
            if (Telerik.Windows.DragDrop.Behaviors.DataObjectHelper.GetDataPresent(data, typeof(Meeting), false))
            {
                var customers = Telerik.Windows.DragDrop.Behaviors.DataObjectHelper.GetData(data, typeof(Customer), true) as IEnumerable;
                if (customers != null)
                {
                    var newApp = customers.OfType<Customer>().Select(c => new Appointment { Subject = c.Name });

                    return newApp;
                }
            }

            return base.ConvertDraggedData(data);
        }
        // << radscheduleview-features-draganddrop-block_7-cs

        // >> radscheduleview-features-draganddrop-block_8-cs
        public override IEnumerable<IOccurrence> CoerceDraggedItems(DragDropState state)
        {
            var resource = (state.Appointment as Appointment).Resources.First();
            var allAppointments = state.SourceAppointmentsSource.Cast<IOccurrence>();
            var desiredAppointments = allAppointments.Where(a => (a as Appointment).Resources.Any(r => r == resource));

            return desiredAppointments;
        }
        // << radscheduleview-features-draganddrop-block_8-cs


    }
    class MyCustomClass2 : ScheduleViewDragDropBehavior
    {
        // >> radscheduleview-features-draganddrop-block_10-cs
        public override bool CanResize(DragDropState state)
        {
            var destinationSlot = state.DestinationSlots.First() as Slot;
            var duration = destinationSlot.End - destinationSlot.Start;

            if (duration <= new TimeSpan(0, 30, 0) || duration >= new TimeSpan(2, 0, 1))
            {
                this.ResizeCursor = Cursors.Wait;
                return false;
            }

            this.ResizeCursor = Cursors.SizeNS;
            return base.CanResize(state);
        }
        // << radscheduleview-features-draganddrop-block_10-cs
    }
    class Meeting
    {

    }
    class Customer
    {
        public string Name { get; internal set; }
    }
}