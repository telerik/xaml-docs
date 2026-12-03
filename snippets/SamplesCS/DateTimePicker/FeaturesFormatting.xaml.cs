using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.DateTimePicker
{
    public partial class FeaturesFormatting : Window
    {
        public FeaturesFormatting()
        {
            this.InitializeComponent();
        }

        private void Block3Method()
        {
            // >> raddatetimepicker-features-formatting-block_3-cs
            this.radDateTimePicker.Culture = new System.Globalization.CultureInfo("de");
            // << raddatetimepicker-features-formatting-block_3-cs
        }

        private void Block4Method()
        {
            // >> raddatetimepicker-features-formatting-block_4-cs
            this.radDateTimePicker.Culture = new System.Globalization.CultureInfo("en-US");
            this.radDateTimePicker.Culture.DateTimeFormat.ShortDatePattern = "dd-MMM";
            this.radDateTimePicker.Culture.DateTimeFormat.ShortTimePattern = "h tt";
            // << raddatetimepicker-features-formatting-block_4-cs
        }
    }
}