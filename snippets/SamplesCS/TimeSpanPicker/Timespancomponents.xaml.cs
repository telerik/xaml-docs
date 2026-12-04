using Telerik.Windows.Controls;
using System.Windows;
using System;

namespace WpfApplication.SamplesCS.TimeSpanPicker
{
    public partial class Timespancomponents : Window
    {
        public Timespancomponents()
        {
            this.InitializeComponent();
        }

        private void Block2Wrapper()
        {
            // >> radtimespanpicker-timespancomponents-block_2-cs
            RadTimeSpanPicker timeSpanPicker = new RadTimeSpanPicker();
            DayTimeSpanComponent dayComponent = new DayTimeSpanComponent();
            HourTimeSpanComponent hourComponent = new HourTimeSpanComponent();
            MinuteTimeSpanComponent minuteComponent = new MinuteTimeSpanComponent();
            SecondTimeSpanComponent secondComponent = new SecondTimeSpanComponent();
            MillisecondTimeSpanComponent millisecondComponent = new MillisecondTimeSpanComponent();
            timeSpanPicker.TimeSpanComponents.Add(dayComponent);
            timeSpanPicker.TimeSpanComponents.Add(hourComponent);
            timeSpanPicker.TimeSpanComponents.Add(minuteComponent);
            timeSpanPicker.TimeSpanComponents.Add(secondComponent);
            timeSpanPicker.TimeSpanComponents.Add(millisecondComponent);
            // << radtimespanpicker-timespancomponents-block_2-cs
        }

    }
}
namespace WpfApplication.SamplesCS.TimeSpanPicker
{
    // >> radtimespanpicker-timespancomponents-block_4-cs
    public class WeekTimeSpanComponent : StepTimeSpanComponentBase
    {
        protected override Freezable CreateInstanceCore()
        {
            return new WeekTimeSpanComponent();
        }
        //....
        // << radtimespanpicker-timespancomponents-block_4-cs

        // >> radtimespanpicker-timespancomponents-block_6-cs
        public override long GetTicksFromItem(object item)
        {
            if (item != null)
            {
                var ticksForOneUnitMultiplier = 7;
                decimal selectedItemDecimal;
                if (decimal.TryParse(item.ToString(), out selectedItemDecimal))
                {
                    return TimeSpan.FromDays((double)(ticksForOneUnitMultiplier * selectedItemDecimal)).Ticks;
                }
            }

            return 0;
        }
        // << radtimespanpicker-timespancomponents-block_6-cs

    }
}