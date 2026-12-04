using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.DateTimePicker
{
    public partial class FeaturesCommands : Window
    {
        public FeaturesCommands()
        {
            this.InitializeComponent();
        }

        private void Example1Method()
        {
            // >> raddatetimepicker-features-commands-example_1_settoday_command-cs
            RadDateTimePickerCommands.Close.Execute(null, this.dateTimePicker1);
            // << raddatetimepicker-features-commands-example_1_settoday_command-cs
        }
    }
}