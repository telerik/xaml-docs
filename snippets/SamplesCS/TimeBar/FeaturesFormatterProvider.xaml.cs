using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.TimeBar;
using System;

namespace WpfApplication.SamplesCS.TimeBar
{
    public partial class FeaturesFormatterProvider : Window
    {
        public FeaturesFormatterProvider()
        {
            this.InitializeComponent();
        }



    }
    class WeekFormatterProvider
    {

    }
    class DayFormatterProvider
    {

    }
    // >> radtimebar-features-formatter-provider-block_2-cs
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
    // << radtimebar-features-formatter-provider-block_2-cs
}