using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.DateTimePicker
{
    public partial class FeaturesDateSelectionModes : Window
    {
        public FeaturesDateSelectionModes()
        {
            this.InitializeComponent();
        }

        public partial class MainWindow
        {
            private RadDateTimePicker dateTimePicker;

            private void InitializeComponent()
            {
            }
        }

        // >> raddatetimepicker-features-date-selection-modes-example_2_setting_the_dateselectionmode_property_programmatically-cs
        public partial class MainWindow : Window
        {
            public MainWindow()
            {
                InitializeComponent();
                this.dateTimePicker.DateSelectionMode = Telerik.Windows.Controls.Calendar.DateSelectionMode.Month;
            }

        }
        // << raddatetimepicker-features-date-selection-modes-example_2_setting_the_dateselectionmode_property_programmatically-cs
    }
}