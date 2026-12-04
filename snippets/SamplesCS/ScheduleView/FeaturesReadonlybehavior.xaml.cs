using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.ScheduleView;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesReadonlybehavior : Window
    {
        public FeaturesReadonlybehavior()
        {
            this.InitializeComponent();
        }
    }

    // >> radscheduleview-features-readonlybehavior-block_1-cs
    public class CustomReadonlyBehavior : ReadOnlyBehavior
    {
        public override bool CanSaveAppointment(IReadOnlySettings readOnlySettings, IOccurrence occurrence)
        {
            return base.CanSaveAppointment(readOnlySettings, occurrence);
        }

        public override bool CanEditAppointment(IReadOnlySettings readOnlySettings, IOccurrence occurrence)
        {
            return base.CanEditAppointment(readOnlySettings, occurrence);
        }

        public override bool CanDragAppointment(IReadOnlySettings readOnlySettings, IOccurrence occurrence)
        {
            return base.CanDragAppointment(readOnlySettings, occurrence);
        }

        public override bool CanResizeAppointment(IReadOnlySettings readOnlySettings, IOccurrence occurrence)
        {
            return base.CanResizeAppointment(readOnlySettings, occurrence);
        }

        public override bool CanDeleteAppointment(IReadOnlySettings readOnlySettings, IOccurrence occurrence)
        {
            return base.CanDeleteAppointment(readOnlySettings, occurrence);
        }

        public override bool CanEditSlot(IReadOnlySettings readOnlySettings, Slot slot)
        {
            return base.CanEditSlot(readOnlySettings, slot);
        }
    }
    // << radscheduleview-features-readonlybehavior-block_1-cs

}