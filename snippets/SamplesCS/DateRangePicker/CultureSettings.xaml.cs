using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.DateRangePicker
{
    public partial class CultureSettings : Window
    {
        public CultureSettings()
        {
            this.InitializeComponent();
        }

        private RadDateRangePicker dateRangePicker = new RadDateRangePicker();

        void SetCulture()
        {
            // >> raddaterangepicker-culture-settings-setting_bulgarian_culture-cs
            this.dateRangePicker.Culture = new System.Globalization.CultureInfo("bg-BG");
            // << raddaterangepicker-culture-settings-setting_bulgarian_culture-cs
        }
    }
}