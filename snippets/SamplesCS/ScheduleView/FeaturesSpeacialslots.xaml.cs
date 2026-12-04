using System;
using System.Collections.ObjectModel;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ScheduleView;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesSpeacialslots : Window
    {
        public FeaturesSpeacialslots()
        {
            this.InitializeComponent();
            // >> radscheduleview-features-speacialslots-block_6-cs
            var ReadOnlySlots = new ObservableCollection<Slot>();
            Slot readOnlyslot = new Slot()
            {
                Start = DateTime.MinValue,
                End = DateTime.MaxValue,
                IsReadOnly = true
            };
            readOnlyslot.Resources.Add(new Resource("Team", "Calendar"));
            ReadOnlySlots.Add(readOnlyslot);
            // << radscheduleview-features-speacialslots-block_6-cs
            // >> radscheduleview-features-speacialslots-block_1-cs
            var NonWorkingHours = new ObservableCollection<Slot>();
            DateTime start = new DateTime(2010, 1, 1, 8, 0, 0);
            DateTime end = new DateTime(2010, 1, 1, 18, 0, 0);
            NonWorkingHours.Add(new Slot(end, start.AddDays(1))
            {
                RecurrencePattern = new RecurrencePattern(
                            null, RecurrenceDays.Monday | RecurrenceDays.Tuesday | RecurrenceDays.Wednesday | RecurrenceDays.Thursday, RecurrenceFrequency.Weekly, 1, null, null)
            });

            NonWorkingHours.Add(
                new Slot(end, start.AddDays(3))
                {
                    RecurrencePattern = new RecurrencePattern(
                                null, RecurrenceDays.Friday, RecurrenceFrequency.Weekly, 1, null, null)
                });
            // << radscheduleview-features-speacialslots-block_1-cs
        }

        // >> radscheduleview-features-speacialslots-block_9-cs
        private void scheduleView_ShowDialog(object sender, ShowDialogEventArgs e)
        {
            var appointmentDialog = e.DialogViewModel as AppointmentDialogViewModel;
            if (appointmentDialog != null && appointmentDialog.IsReadOnly)
            {
                e.Cancel = true;
            }
        }
        // << radscheduleview-features-speacialslots-block_9-cs

    }

    // >> radscheduleview-features-speacialslots-block_2-cs
    public class SpecialHourSlotStyleSelector : ScheduleViewStyleSelector
    {
        private Style nonworkingHourStyle;
        public Style NonworkingHourStyle
        {
            get
            {
                return this.nonworkingHourStyle;
            }
            set
            {
                this.nonworkingHourStyle = value;
            }
        }
        public override Style SelectStyle(object item, DependencyObject container, ViewDefinitionBase activeViewDefinition)
        {
            return this.NonworkingHourStyle;
        }
    }
    // << radscheduleview-features-speacialslots-block_2-cs


}