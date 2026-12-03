using Telerik.Windows.Controls;
using System;
using System.Collections.ObjectModel;
using System.Windows;

namespace WpfApplication.SamplesCS.DateTimePicker
{
    public partial class FeaturesBlackoutdates : Window
    {
        public FeaturesBlackoutdates()
        {
            this.InitializeComponent();
        }

#if false
        // >> raddatetimepicker-features-blackoutdates-example_2_setting_the_blackoutdates_property_in_code_behind-cs
        public MainWindow()
        {		
        	InitializeComponent();
        
        	DateTime startDate = DateTime.Today; // note that this will return a date with its hours set to the start of the day (00:00:00). Example: 21.01.2020 00:00:00.00
        	var blackoutDates = new ObservableCollection<DateTime>()
        	{
        		startDate,
        		startDate.AddDays(1),
        		startDate.AddDays(2),
        		startDate.AddDays(3),
        	};
        	this.radDateTimePicker.BlackoutDates = blackoutDates;
        }
        // << raddatetimepicker-features-blackoutdates-example_2_setting_the_blackoutdates_property_in_code_behind-cs
#endif

        // >> raddatetimepicker-features-blackoutdates-example_3_setting_up_the_model-cs
        public class MainViewModel
        {
            public ObservableCollection<DateTime> BlackoutDates { get; set; }

            public MainViewModel()
            {
                DateTime startDate = DateTime.Today; // note that this will return a date with its hours set to the start of the day (00:00:00). Example: 21.01.2020 00:00:00.00
                this.BlackoutDates = new ObservableCollection<DateTime>()
                   {
                       startDate,
                       startDate.AddDays(1),
                       startDate.AddDays(2),
                       startDate.AddDays(3),
                   };
            }
        }
        // << raddatetimepicker-features-blackoutdates-example_3_setting_up_the_model-cs

        private class MainWindow : Window
        {
            private void InitializeComponent()
            {
            }

            // >> raddatetimepicker-features-blackoutdates-example_4_setting_the_data_context-cs
            public MainWindow()
            {
                InitializeComponent();
                this.DataContext = new MainViewModel();
            }
            // << raddatetimepicker-features-blackoutdates-example_4_setting_the_data_context-cs
        }
    }
}