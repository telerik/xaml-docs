using Telerik.Windows.Controls;
using System;
using System.Windows;

namespace WpfApplication.SamplesCS.DateTimePicker
{
    public partial class GettingStarted : Window
    {
        private RadDateTimePicker DateTimePicker;

        public GettingStarted()
        {
            this.InitializeComponent();
        }

        private void Example2And3Method()
        {
            // >> raddatetimepicker-getting-started-example_2_adding_raddatetimepicker_in_code_behind-cs
            RadDateTimePicker radDateTimePicker = new RadDateTimePicker();
            // << raddatetimepicker-getting-started-example_2_adding_raddatetimepicker_in_code_behind-cs

            // >> raddatetimepicker-getting-started-example_3_getting_the_selected_values-cs
            DateTime? userSelectedValue = radDateTimePicker.SelectedValue;
            DateTime? userSelectedDate = radDateTimePicker.SelectedDate;
            TimeSpan? userSelectedTime = radDateTimePicker.SelectedTime;
            // << raddatetimepicker-getting-started-example_3_getting_the_selected_values-cs
        }

        private void Example5Method()
        {
            // >> raddatetimepicker-getting-started-example_5_manually_updating_the_bound_property-cs
            this.DateTimePicker.DateTimeText = this.DateTimePicker.CurrentDateTimeText;
            // << raddatetimepicker-getting-started-example_5_manually_updating_the_bound_property-cs
        }
    }
}