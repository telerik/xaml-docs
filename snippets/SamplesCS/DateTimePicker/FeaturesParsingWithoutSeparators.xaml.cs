using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.DateTimePicker
{
    public partial class FeaturesParsingWithoutSeparators : Window
    {
        public FeaturesParsingWithoutSeparators()
        {
            this.InitializeComponent();
        }

        private void Example2Method()
        {
            // >> raddatetimepicker-features-parsing-without-separators-example_2_setting_the_allowparsingwithoutseparator_in_code-cs
            this.radDateTimePicker.AllowParsingWithoutSeparator = true;
            // << raddatetimepicker-features-parsing-without-separators-example_2_setting_the_allowparsingwithoutseparator_in_code-cs
        }
    }
}