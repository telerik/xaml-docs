using Telerik.Windows.Controls;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace WpfApplication.SamplesCS.DataPager
{
    public partial class HowToChangePageSizeDynamically : Window
    {
        public HowToChangePageSizeDynamically()
        {
            this.InitializeComponent();
        }
    }

    // >> raddatapager-how-to-change-page-size-dynamically-example_1_the_ivalueconverter_responsible_for_generating_the_list_of_page_sizes-cs

    public class CountConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var itemCount = (int)value;
            List<int> result = new List<int>();
            for (int i = 1; i < itemCount; i++)
            {
                if (i % 5 == 0)
                {
                    result.Add(i);
                }
            }
            return result;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value;
        }
    }
    // << raddatapager-how-to-change-page-size-dynamically-example_1_the_ivalueconverter_responsible_for_generating_the_list_of_page_sizes-cs
}