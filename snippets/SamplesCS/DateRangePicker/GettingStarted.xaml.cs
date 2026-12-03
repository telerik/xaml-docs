using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.DateRangePicker
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
        }

        private RadDateRangePicker dateRangePicker = new RadDateRangePicker();

        void ShowDropDown()
        {
            // >> raddaterangepicker-getting-started-showing_the_drop_down_programmatically-cs
            this.dateRangePicker.IsDropDownOpen = true;
            // << raddaterangepicker-getting-started-showing_the_drop_down_programmatically-cs
        }


    }
}