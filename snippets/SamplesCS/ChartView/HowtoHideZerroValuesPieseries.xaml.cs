using System;
using Telerik.Charting;
using System.Windows;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Data;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class HowtoHideZerroValuesPieseries : Window
    {
        public HowtoHideZerroValuesPieseries()
        {
            this.InitializeComponent();
        }
    }
    // >> radchartview-howto-hide-zerro-values-pieseries-example_2_custom_ivalueconverter-xaml
    public class OpacityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            double slicesValue = double.Parse(value.ToString());
            if (slicesValue == 0)
            {
                return 0;
            }
            return 1;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    // << radchartview-howto-hide-zerro-values-pieseries-example_2_custom_ivalueconverter-xaml

    // >> radchartview-howto-hide-zerro-values-pieseries-example_4_override_the_getlabelconnector_method_of_pieseries-cs
    public class CustomPieSeries : PieSeries
    {
        protected override List<Point> GetLabelConnector(ChartSeriesLabelPositionInfo info)
        {
            var label = info.DataPoint.Label.ToString();
            if (label == "0%")
            {
                return new List<Point>() { new Point(), new Point() };
            }
            return base.GetLabelConnector(info);
        }
    }
    // << radchartview-howto-hide-zerro-values-pieseries-example_4_override_the_getlabelconnector_method_of_pieseries-cs
}