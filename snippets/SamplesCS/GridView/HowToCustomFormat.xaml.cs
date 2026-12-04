using System.Threading;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class HowToCustomFormat : Window
    {
        public HowToCustomFormat()
        {
            this.InitializeComponent();

            // >> radgridview-how-to-custom-format-example_1_defining_custom_formatting-cs
            System.Globalization.CultureInfo cultureInfo = new System.Globalization.CultureInfo("en-US");
            System.Globalization.DateTimeFormatInfo dateTimeInfo =
            new System.Globalization.DateTimeFormatInfo();
            dateTimeInfo.LongDatePattern = "dd--MMM--yyyy";
            dateTimeInfo.ShortDatePattern = "dd--MMM--yy";
            cultureInfo.DateTimeFormat = dateTimeInfo;
            cultureInfo.NumberFormat.NumberGroupSeparator = "/";
            cultureInfo.NumberFormat.NegativeSign = "/";

            Thread.CurrentThread.CurrentCulture = cultureInfo;
            Thread.CurrentThread.CurrentUICulture = cultureInfo;
            // << radgridview-how-to-custom-format-example_1_defining_custom_formatting-cs
        }
    }
}