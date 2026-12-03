using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Windows.Controls;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.TimePicker
{
    public partial class FeaturesRadtimepickerDynamicCreation : Window
    {
        public FeaturesRadtimepickerDynamicCreation()
        {
            this.InitializeComponent();
        }

        private void timePicker_SelectedTimeChanged(object sender, SelectionChangedEventArgs e)
        {
        }

        private void Block2Wrapper()
        {
            // >> radtimepicker-features-radtimepicker-dynamic-creation-block_2-cs
            RadTimePicker timePicker = new RadTimePicker();
            // << radtimepicker-features-radtimepicker-dynamic-creation-block_2-cs
        }

    }
}
namespace WpfApplication.SamplesCS.TimePicker.Scenario4
{
    public partial class Page : UserControl
    {
        private RadTimePicker timePicker;
        private TextBlock text;
        private void InitializeComponent() { }
    }

    // >> radtimepicker-features-radtimepicker-dynamic-creation-block_4-cs
    public partial class Page : UserControl
    {
        public Page()
        {
            InitializeComponent();
            this.timePicker.SelectionChanged += new
                          SelectionChangedEventHandler(timePicker_SelectedTimeChanged);
        }
        void timePicker_SelectedTimeChanged(object sender, EventArgs e)
        {
            this.text.Text = timePicker.SelectedTime.ToString();
        }
        // << radtimepicker-features-radtimepicker-dynamic-creation-block_4-cs
    }
}
namespace WpfApplication.SamplesCS.TimePicker.Scenario6
{
    public partial class Page : UserControl
    {
        private RadTimePicker timePicker;
        private void InitializeComponent() { }
    }

    // >> radtimepicker-features-radtimepicker-dynamic-creation-block_6-cs
    public partial class Page : UserControl
    {
        public Page()
        {
            InitializeComponent();
            this.timePicker.TimeInterval = new TimeSpan(0, 25, 0);
            this.timePicker.StartTime = new TimeSpan(2, 0, 0);
        }
        // << radtimepicker-features-radtimepicker-dynamic-creation-block_6-cs
    }
}
namespace WpfApplication.SamplesCS.TimePicker.Scenario7
{
    public partial class Page : UserControl
    {
        private Button buttonBind;
        private RadTimePicker timePicker;
        private void InitializeComponent() { }
    }

    // >> radtimepicker-features-radtimepicker-dynamic-creation-block_7-cs
    public partial class Page : UserControl
    {
        public Page()
        {
            InitializeComponent();
            this.buttonBind.Click += new RoutedEventHandler(buttonBind_Click);
        }
        void buttonBind_Click(object sender, RoutedEventArgs e)
        {
            this.timePicker.ClockItemsSource = LoadDataObjects();
        }
        public ObservableCollection<TimeSpan> LoadDataObjects()
        {
            ObservableCollection<TimeSpan> times = new ObservableCollection<TimeSpan>()
            {
               new TimeSpan(9,0,0),
               new TimeSpan(10,0,0),
               new TimeSpan(10,5,0),
               new TimeSpan(10,22,0),
               new TimeSpan(10,38,0),
               new TimeSpan(11,54,0),
               new TimeSpan(12,56,0),
               new TimeSpan(12,59,0)
            };
            return times;
        }
        // << radtimepicker-features-radtimepicker-dynamic-creation-block_7-cs
    }
}