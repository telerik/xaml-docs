using Telerik.Windows.Controls;
using System;
using System.Windows;
using Telerik.Windows.Controls.DateRangePicker;

namespace WpfApplication.SamplesCS.DateRangePicker
{
    public partial class CustomRanges : Window
    {
        public CustomRanges()
        {
            this.InitializeComponent();
        }

        // >> raddaterangepicker-custom-ranges-adding_and_removing_ranges_in_the_customrangesloadingeventargs_event_handler-cs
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
        // << raddaterangepicker-custom-ranges-adding_and_removing_ranges_in_the_customrangesloadingeventargs_event_handler-cs


    }
}