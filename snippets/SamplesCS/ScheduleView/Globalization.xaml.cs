using Telerik.Windows.Controls;
using System.Windows;
using System.Globalization;
using System.Threading;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class Globalization : Window
    {
        public Globalization()
        {
            this.InitializeComponent();
        }

        private void ConfigureCulture()
        {
            // >> radscheduleview-globalization-block_1-cs
            CultureInfo arSA = CultureInfo.CreateSpecificCulture("ar-SA");
            Thread.CurrentThread.CurrentCulture = arSA;
            Thread.CurrentThread.CurrentUICulture = arSA;
            arSA.DateTimeFormat.Calendar = new HijriCalendar();
            // << radscheduleview-globalization-block_1-cs
        }

    }
}