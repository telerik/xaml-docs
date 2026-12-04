using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.ScheduleView;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesNavigationbehavior : Window
    {
        public FeaturesNavigationbehavior()
        {
            this.InitializeComponent();
        }
    }

    // >> radscheduleview-features-navigationbehavior-block_1-cs
    public class CustomNavigationBehavior : DefaultNavigationBehavior
    {
        public override void Navigate(NavigationData data, NavigationDirection direction)
        {
            // Prevent navigation for the Home key
            if (direction == NavigationDirection.First)
            {
                return;
            }
            // Prevent navigation for the End key
            else if (direction == NavigationDirection.Last)
            {
                return;
            }

            var slotSelectionService = data.ServiceProvider.GetService<SlotSelectionService>();
            var currentSlot = slotSelectionService.GetSelection();

            if (currentSlot != null)
            {
                // Prevent navigation to the right, if we have selected the slot for 24th of September
                if (currentSlot.End.Month == 9 && currentSlot.End.Day == 24 && direction == NavigationDirection.Right)
                {
                    return;
                }
            }

            base.Navigate(data, direction);
        }
    }
    // << radscheduleview-features-navigationbehavior-block_1-cs

}