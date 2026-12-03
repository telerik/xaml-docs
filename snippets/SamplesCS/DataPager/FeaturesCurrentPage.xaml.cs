using Telerik.Windows.Controls;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace WpfApplication.SamplesCS.DataPager
{
    public partial class FeaturesCurrentPage : Window
    {
        public FeaturesCurrentPage()
        {
            this.InitializeComponent();
        }
    }

    // >> raddatapager-features-current-page-block_1-cs

    public class IndexToNumberConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (int)value + 1;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (int)value - 1;
        }
    }
    // << raddatapager-features-current-page-block_1-cs
}