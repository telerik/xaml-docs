using System;
using System.Globalization;
using System.Threading;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Calendar
{
    public partial class FeaturesGlobalization : Window
    {
        RadCalendar calendar;
        public FeaturesGlobalization()
        {
            this.InitializeComponent();
            // >> radcalendar-features-globalization-example_1_setting_the_default_calendar_application_wide-cs
            CultureInfo arSA = CultureInfo.CreateSpecificCulture("ar-SA");
            Thread.CurrentThread.CurrentCulture = arSA;
            Thread.CurrentThread.CurrentUICulture = arSA;
            arSA.DateTimeFormat.Calendar = new HijriCalendar();
            // << radcalendar-features-globalization-example_1_setting_the_default_calendar_application_wide-cs


        }
        void SetCulture()
        {
            // >> radcalendar-features-globalization-example_2_setting_the_calendar_for_a_specific_radcalendar_instance-cs
            CultureInfo arSA = CultureInfo.CreateSpecificCulture("ar-SA");
            arSA.DateTimeFormat.Calendar = new HijriCalendar();
            calendar.Culture = arSA;
            // << radcalendar-features-globalization-example_2_setting_the_calendar_for_a_specific_radcalendar_instance-cs
        }


    }
}