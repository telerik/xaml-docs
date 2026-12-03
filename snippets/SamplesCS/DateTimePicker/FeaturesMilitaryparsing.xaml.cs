using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.DateTimePicker
{
    public partial class FeaturesMilitaryparsing : Window
    {
        public FeaturesMilitaryparsing()
        {
            this.InitializeComponent();
        }

        private void Block2Method()
        {
            // >> raddatetimepicker-features-militaryparsing-block_2-cs
            this.radDateTimePicker.Culture = new System.Globalization.CultureInfo("en-US");
            this.radDateTimePicker.Culture.DateTimeFormat.ShortDatePattern = "ddMMyyyy";
            this.radDateTimePicker.Culture.DateTimeFormat.ShortTimePattern = "HHmm";
            // << raddatetimepicker-features-militaryparsing-block_2-cs
        }
    }
}