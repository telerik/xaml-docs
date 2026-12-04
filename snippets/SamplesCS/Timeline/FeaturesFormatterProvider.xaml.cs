using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Timeline
{
    public partial class FeaturesFormatterProvider : Window
    {
        public FeaturesFormatterProvider()
        {
            this.InitializeComponent();
        }

    }
}
namespace WpfApplication.SamplesCS.Timeline
{
    using System;
    // >> radtimeline-features-formatter-provider-block_2-cs
    using Telerik.Windows.Controls.TimeBar;

    public class HourFormatterProvider : IIntervalFormatterProvider
    {
        private static Func<DateTime, string>[] formatters;
        private Func<DateTime, string>[] intervalSpanFormatters;

        static HourFormatterProvider()
        {
            formatters = new Func<DateTime, string>[]
            {
                date => date.ToString("H:mm"),
                date => date.ToString("HH")
            };
        }

        public Func<DateTime, string>[] GetFormatters(IntervalBase interval)
        {
            return formatters;
        }

        public Func<DateTime, string>[] GetIntervalSpanFormatters(IntervalBase interval)
        {
            if (this.intervalSpanFormatters == null)
            {
                this.intervalSpanFormatters = new Func<DateTime, string>[]
                {
                    date => String.Format("{0} - {1}", date.ToString("dddd H:mm"), interval.IncrementByCurrentInterval(date).ToString("H:mm"))
                };
            }

            return this.intervalSpanFormatters;
        }
    }
    // << radtimeline-features-formatter-provider-block_2-cs

    public class WeekFormatterProvider : Telerik.Windows.Controls.TimeBar.IIntervalFormatterProvider
    {
        public Func<DateTime, string>[] GetFormatters(Telerik.Windows.Controls.TimeBar.IntervalBase interval)
        {
            return new Func<DateTime, string>[] { date => date.ToString("MMM dd") };
        }

        public Func<DateTime, string>[] GetIntervalSpanFormatters(Telerik.Windows.Controls.TimeBar.IntervalBase interval)
        {
            return new Func<DateTime, string>[] { date => date.ToString("MMM dd") };
        }
    }

    public class DayFormatterProvider : Telerik.Windows.Controls.TimeBar.IIntervalFormatterProvider
    {
        public Func<DateTime, string>[] GetFormatters(Telerik.Windows.Controls.TimeBar.IntervalBase interval)
        {
            return new Func<DateTime, string>[] { date => date.ToString("dd") };
        }

        public Func<DateTime, string>[] GetIntervalSpanFormatters(Telerik.Windows.Controls.TimeBar.IntervalBase interval)
        {
            return new Func<DateTime, string>[] { date => date.ToString("dd") };
        }
    }
}