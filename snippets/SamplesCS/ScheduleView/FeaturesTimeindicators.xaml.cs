using Telerik.Windows.Controls;
using System.Windows;
using System;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesTimeindicators : Window
    {
        public FeaturesTimeindicators()
        {
            this.InitializeComponent();
        }

        private RadScheduleView radScheduleView = new RadScheduleView();

        private void ConfigureTimeIndicators()
        {
            // >> radscheduleview-features-timeindicators-block_2-cs
            var collection = new TimeIndicatorsCollection();
            collection.Add(new TimeIndicator() { Location = CurrentTimeIndicatorLocation.WholeArea });
            collection.Add(new TimeIndicator() { Location = CurrentTimeIndicatorLocation.WholeArea, Offset = new TimeSpan(-2, -15, 0) });
            this.radScheduleView.TimeIndicatorsCollection = collection;
            // << radscheduleview-features-timeindicators-block_2-cs
        }
    }
    // >> radscheduleview-features-timeindicators-block_3-cs
    public class CustomTimeIndicator : TimeIndicator
    {
        public DateTime DateTime { get; set; }

        public override DateTime GetDateTime()
        {
            return this.DateTime;
        }
    }
    // << radscheduleview-features-timeindicators-block_3-cs

}