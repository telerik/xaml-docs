using System;
using System.Collections.ObjectModel;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Calendar
{
    public partial class FeaturesBlackoutdates : Window
    {
        public FeaturesBlackoutdates()
        {
            this.InitializeComponent();
        }

        // >> radcalendar-features-blackoutdates-block_1-cs
        public ObservableCollection<DateTime> BlackoutDates { get; set; }
        // << radcalendar-features-blackoutdates-block_1-cs


    }
    class MyViewModel
    {
        ObservableCollection<DateTime> BlackoutDates;

        // >> radcalendar-features-blackoutdates-block_2-cs
        public MyViewModel()

        {
            this.BlackoutDates = new ObservableCollection<DateTime>()
                {
                    new DateTime(2012, 8, 6),
                    new DateTime(2012, 8, 7),
                    new DateTime(2012, 8, 8),
                    new DateTime(2012, 8, 9),
                    new DateTime(2012, 8, 10),
                    new DateTime(2012, 8, 11),
                    new DateTime(2012, 8, 12),
                    new DateTime(2012, 8, 20),
                    new DateTime(2012, 8, 21),
                    new DateTime(2012, 8, 22),
                    new DateTime(2012, 8, 23),
                    new DateTime(2012, 8, 24),
                    new DateTime(2012, 8, 25),
                    new DateTime(2012, 8, 26),
                };
        }
        // << radcalendar-features-blackoutdates-block_2-cs
    }

}