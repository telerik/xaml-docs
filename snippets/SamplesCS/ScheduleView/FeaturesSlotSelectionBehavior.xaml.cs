using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.ScheduleView;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesSlotSelectionBehavior : Window
    {
        public FeaturesSlotSelectionBehavior()
        {
            this.InitializeComponent();
        }

        // >> radscheduleview-features-slot-selection-behavior-block_1-cs
        public class CustomSlotSelectionBehavior : SlotSelectionBehavior
        {
        }
        // << radscheduleview-features-slot-selection-behavior-block_1-cs



    }
    // >> radscheduleview-features-slot-selection-behavior-block_2-cs
    public class CustomSlotSelectionBehavior : SlotSelectionBehavior
    {
        protected override Slot GetSelectionOverride(SlotSelectionState state, Slot currentSlot)
        {
            Slot newSlotSelection = new Slot(currentSlot.Start, currentSlot.End.AddMinutes(30));
            return base.GetSelectionOverride(state, newSlotSelection);
        }
    }
    // << radscheduleview-features-slot-selection-behavior-block_2-cs
}