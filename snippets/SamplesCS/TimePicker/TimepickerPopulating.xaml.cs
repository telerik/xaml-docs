using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.TimePicker
{
    public partial class TimepickerPopulating : Window
    {
        public TimepickerPopulating()
        {
            this.InitializeComponent();
        }

        private void Block2Wrapper()
        {
            // >> radtimepicker-timepicker-populating-block_2-cs
            timePicker.SelectedTime = new TimeSpan(15, 0, 0);
            // << radtimepicker-timepicker-populating-block_2-cs
        }

    }

    public class DataBinding
    {
        private RadTimePicker radTimePicker;

        // >> radtimepicker-timepicker-populating-block_5-cs
        public DataBinding()
        {
            this.radTimePicker.ClockItemsSource = this.LoadDataObjects();
        }
        public ObservableCollection<TimeSpan> LoadDataObjects()
        {
            ObservableCollection<TimeSpan> times = new ObservableCollection<TimeSpan>()
        {
           new TimeSpan(9,0,0),
           new TimeSpan(10,0,0),
           new TimeSpan(10,5,0),
           new TimeSpan(10,22,0),
        };
            return times;
        }
        // << radtimepicker-timepicker-populating-block_5-cs

    }
}