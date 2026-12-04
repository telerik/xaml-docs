using Telerik.Windows.Controls;
using System.Globalization;
using System.Threading;
using System.Windows;

namespace WpfApplication.SamplesCS.DateTimePicker
{
    public partial class HowToSetCulture : Window
    {
        public HowToSetCulture()
        {
            this.InitializeComponent();
        }

        private void Block1Method()
        {
            // >> raddatetimepicker-how-to-set-culture-block_1-cs
            InitializeComponent();

            var culture = new CultureInfo("en-US");
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
            // << raddatetimepicker-how-to-set-culture-block_1-cs
        }

        private void Block2Method()
        {
            // >> raddatetimepicker-how-to-set-culture-block_2-cs
            InitializeComponent();

            var culture = new CultureInfo("en-US");
            var dtfInfo = new DateTimeFormatInfo
            {
                ShortDatePattern = "MM-dd-yyyy",
                ShortTimePattern = "HH:mm",
                DateSeparator = "-"
            };
            culture.DateTimeFormat = dtfInfo;
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
            // << raddatetimepicker-how-to-set-culture-block_2-cs
        }

        private void Block3Method()
        {
            // >> raddatetimepicker-how-to-set-culture-block_3-cs
            InitializeComponent();

            var culture = new CultureInfo("en-US");
            var dtfInfo = new DateTimeFormatInfo
            {
                ShortDatePattern = "MM-dd-yyyy",
                ShortTimePattern = "HH:mm"
            };
            culture.DateTimeFormat = dtfInfo;
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
            // << raddatetimepicker-how-to-set-culture-block_3-cs
        }
    }
}