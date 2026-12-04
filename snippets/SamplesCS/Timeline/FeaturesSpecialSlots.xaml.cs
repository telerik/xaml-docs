using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Timeline
{
    public partial class FeaturesSpecialSlots : Window
    {
        public FeaturesSpecialSlots()
        {
            this.InitializeComponent();
        }

    }
}
namespace WpfApplication.SamplesCS.Timeline
{
    using System;
    // >> radtimeline-features-special-slots-block_1-cs
    using Telerik.Windows.Controls;
    using Telerik.Windows.Controls.TimeBar;

    public class WeekendsGenerator : ITimeRangeGenerator
    {
        public System.Collections.Generic.IEnumerable<IPeriodSpan> GetRanges(SelectionRange<DateTime> visibleRange)
        {
            TimeSpan slotSpan = TimeSpan.FromDays(2);
            var differenceFirstVisible = DayOfWeek.Saturday - visibleRange.Start.DayOfWeek;
            DateTime day = new DateTime(visibleRange.Start.Year, visibleRange.Start.Month, visibleRange.Start.Day);

            for (DateTime current = day.AddDays(differenceFirstVisible); current < visibleRange.End; current += TimeSpan.FromDays(7))
            {
                yield return new PeriodSpan(current, slotSpan);
            }
        }
    }
    // << radtimeline-features-special-slots-block_1-cs
}