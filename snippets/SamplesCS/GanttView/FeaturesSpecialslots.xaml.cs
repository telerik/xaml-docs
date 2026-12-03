using Telerik.Windows.Controls;
using System.Windows;
using System;
using Telerik.Windows.Controls.Scheduling;

namespace WpfApplication.SamplesCS.GanttView
{
    public partial class FeaturesSpecialslots : Window
    {
        public FeaturesSpecialslots()
        {
            this.InitializeComponent();
        }
    }
}

namespace WpfApplication.SamplesCS.GanttView.FeaturesSpecialslotsNS
{
    // >> radganttview-features-specialslots-block_3-cs
    public class CustomRangeGenerator : ViewModelBase, IRangeGenerator
    {
        public System.Collections.Generic.IEnumerable<IDateRange> GetRanges(IDateRange visibleRange)
        {
            for (DateTime current = visibleRange.Start; current < visibleRange.End; current += TimeSpan.FromDays(1))
            {
                int addDays = (int)current.DayOfWeek;
                if (addDays < 7 && (int)current.DayOfWeek % 2 != 0)
                {
                    yield return new DateRange(current, current.AddDays(1));
                    addDays = addDays + 1;
                }
            }
        }
    }
    // << radganttview-features-specialslots-block_3-cs
}