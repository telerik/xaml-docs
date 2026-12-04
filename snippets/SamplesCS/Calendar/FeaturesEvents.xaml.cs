using System;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Calendar
{
    public partial class FeaturesEvents : Window
    {
        public FeaturesEvents()
        {
            this.InitializeComponent();
            // >> radcalendar-features-events-block_3-cs
            this.LayoutRoot.AddHandler(RadCalendar.SelectionChangedEvent, new SelectionChangedEventHandler(OnCalendarSelectionChanged));
            // << radcalendar-features-events-block_3-cs
        }
        private void OnCalendarSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
        }

        public partial class Default_Cs : UserControl
        {
            void InitializeComponent()
            {

            }
            RadCalendar calendar;
            TextBox message;
            // >> radcalendar-features-events-block_1-cs
            public Default_Cs()
            {
                this.InitializeComponent();
                calendar.SelectionChanged += calendar_SelectionChanged;

                calendar.SelectionChanged += calendar_SelectionChanged;
            }

            void calendar_SelectionChanged(object sender, SelectionChangedEventArgs e)
            {
                message.Text = String.Format("{0} dates have been selected.", calendar.SelectedDates.Count);
            }
            // << radcalendar-features-events-block_1-cs
        }



    }

}