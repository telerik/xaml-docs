using Telerik.Windows.Controls;
using System;
using System.Collections.ObjectModel;
using System.Windows;

namespace WpfApplication.SamplesCS.DateTimePicker
{
    public partial class FeaturesClockItems : Window
    {
        public FeaturesClockItems()
        {
            this.InitializeComponent();
        }

        private class ClockItemsSample : Window
        {
            private RadDateTimePicker radDateTimePicker;

            private void InitializeComponent()
            {
            }

            // >> raddatetimepicker-features-clock-items-block_2-cs
            public ClockItemsSample()
            {
                InitializeComponent();
                this.radDateTimePicker.ClockItemsSource = this.LoadDataObjects();
            }

            public ObservableCollection<TimeSpan> LoadDataObjects()
            {
                ObservableCollection<TimeSpan> times = new ObservableCollection<TimeSpan>()
            {
                new TimeSpan(9,0,0),
                new TimeSpan(10,0,0),
                new TimeSpan(10,5,0),
                new TimeSpan(10,22,0),
                new TimeSpan(13,15,0)
            };
                return times;
            }
            // << raddatetimepicker-features-clock-items-block_2-cs
        }
    }
}