using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.TimeBar;
using System;

namespace WpfApplication.SamplesCS.TimeBar
{
    public partial class FeaturesSpecialSlots : Window
    {
        public FeaturesSpecialSlots()
        {
            this.InitializeComponent();
        }
    }
    // >> radtimebar-features-special-slots-block_1-cs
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
    // << radtimebar-features-special-slots-block_1-cs
}