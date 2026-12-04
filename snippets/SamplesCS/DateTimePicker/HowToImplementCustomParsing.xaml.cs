using Telerik.Windows.Controls;
using System;
using System.Windows;

namespace WpfApplication.SamplesCS.DateTimePicker
{
    public partial class HowToImplementCustomParsing : Window
    {
        public HowToImplementCustomParsing()
        {
            this.InitializeComponent();
        }

        // >> raddatetimepicker-how-to-implement-custom-parsing-block_2-cs
        private void radDateTimePicker_ParseDateTimeValue(object sender, Telerik.Windows.Controls.ParseDateTimeEventArgs args)
        {
            string input = args.TextToParse.ToLower();
            System.Globalization.DateTimeFormatInfo formatInfo = new System.Globalization.DateTimeFormatInfo();
            int monthIndex = 1;
            foreach (string month in formatInfo.MonthNames)
            {
                if (input.Contains(month.ToLower()) == true)
                    break;
                monthIndex++;
            }
            if (monthIndex < 12)
            {
                args.Result = new DateTime(2010, monthIndex, 1);
            }
            else
            {
                args.IsParsingSuccessful = false;
            }
        }
        // << raddatetimepicker-how-to-implement-custom-parsing-block_2-cs
    }
}