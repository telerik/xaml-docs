using System;
using Telerik.Charting;
using System.Windows;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Data;
using Telerik.Windows.Controls;
using System.Windows.Media;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class FeaturesBehaviorsTooltip : Window
    {
        public FeaturesBehaviorsTooltip()
        {
            this.InitializeComponent();
        }


    }
    // >> radchartview-features-behaviors-tooltip-example_8_converters_implementation-cs
    public class QuarterToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value == null)
            {
                return Visibility.Collapsed;
            }

            return Visibility.Visible;
        }
        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    public class ProfitToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            double profitDifference = (double)value;
            if (profitDifference < 0)
            {
                return new SolidColorBrush(Colors.Red);
            }
            if (profitDifference > 0)
            {
                return new SolidColorBrush(Colors.Green);
            }
            return new SolidColorBrush(Colors.Green);
        }
        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    // << radchartview-features-behaviors-tooltip-example_8_converters_implementation-cs
    public partial class MyPage
    {
        RadCartesianChart chart = new RadCartesianChart();

        // >> radchartview-features-behaviors-tooltip-example_4_populating_and_setting_the_data-cs
        public MyPage()
        {
            List<ProfitDifferenceContext> items = CreateItems();
            this.chart.Series[0].ItemsSource = items;
        }

        private List<ProfitDifferenceContext> CreateItems()
        {
            List<ProfitDifferenceContext> items = new List<ProfitDifferenceContext>();
            Random r = new Random();
            const int itemsCount = 4;
            for (int i = 0; i < itemsCount; i++)
            {
                ProfitDifferenceContext profitDiffContext = new ProfitDifferenceContext()
                {
                    Quarter = string.Format("Q{0}", i + 1),
                    Profit = r.Next(1, 20),
                };
                items.Add(profitDiffContext);
            }
            for (int i = 0; i < itemsCount; i++)
            {
                ProfitDifferenceContext profitDiffContext = items[i];
                if (i > 0)
                {
                    ProfitDifferenceContext prevPoint = items[i - 1];
                    profitDiffContext.PreviousDifference = profitDiffContext.Profit - prevPoint.Profit;
                    profitDiffContext.PreviousQuarter = prevPoint.Quarter;
                }
                if (i < itemsCount - 1)
                {
                    ProfitDifferenceContext nextPoint = items[i + 1];
                    profitDiffContext.NextDifference = nextPoint.Profit - nextPoint.Profit;
                    profitDiffContext.NextQuarter = nextPoint.Quarter;
                }
            }
            return items;
        }
        // << radchartview-features-behaviors-tooltip-example_4_populating_and_setting_the_data-cs
    }

    // >> radchartview-features-behaviors-tooltip-example_3_defining_the_data_model-cs
    public class ProfitDifferenceContext
    {
        public string Quarter
        {
            get;
            set;
        }
        public double Profit
        {
            get;
            set;
        }
        public object PreviousQuarter
        {
            get;
            set;
        }
        public double PreviousDifference
        {
            get;
            set;
        }
        public object NextQuarter
        {
            get;
            set;
        }
        public double NextDifference
        {
            get;
            set;
        }
    }
    // << radchartview-features-behaviors-tooltip-example_3_defining_the_data_model-cs
}