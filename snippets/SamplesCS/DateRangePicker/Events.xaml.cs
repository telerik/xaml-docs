using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.DateRangePicker;
using System;

namespace WpfApplication.SamplesCS.DateRangePicker
{
    public partial class Events : Window
    {
        public Events()
        {
            this.InitializeComponent();
        }

        // >> raddaterangepicker-events-customrangesloading_event_handler-cs
        private void RadDateRangePicker_CustomRangesLoading(object sender, CustomRangesLoadingEventArgs e)
        {
            // removes the first predefined range
            e.CustomRanges.RemoveAt(0);

            // adds a new custom range
            var newRange = new CustomRange("Last 42 days")
            {
                StartDate = DateTime.Today.AddDays(-42),
                EndDate = DateTime.Today
            };
            e.CustomRanges.Add(newRange);
        }
        // << raddaterangepicker-events-customrangesloading_event_handler-cs
    }
}