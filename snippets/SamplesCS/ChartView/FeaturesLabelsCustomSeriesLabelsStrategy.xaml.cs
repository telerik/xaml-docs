using System;
using Telerik.Charting;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class FeaturesLabelsCustomSeriesLabelsStrategy : Window
    {
        public FeaturesLabelsCustomSeriesLabelsStrategy()
        {
            this.InitializeComponent();
        }
        public class MyCustomLabelStrategy : ChartSeriesLabelStrategy
        {
            // >> radchartview-features-labels-custom-series-labels-strategy-example_1_setting_labelstrategyoptions-cs
            public override LabelStrategyOptions Options
            {
                get
                {
                    return LabelStrategyOptions.Content | LabelStrategyOptions.Arrange;
                }
            }
            // << radchartview-features-labels-custom-series-labels-strategy-example_1_setting_labelstrategyoptions-cs
        }


        // >> radchartview-features-labels-custom-series-labels-strategy-example_2_defining_view_models-cs
        public class DataItem
        {
            public string Category { get; set; }
            public double Value { get; set; }
        }

        public class MainViewModel
        {
            public ObservableCollection<ObservableCollection<DataItem>> SeriesData { get; set; }
            private Random r = new Random();
            public MainViewModel()
            {
                this.SeriesData = new ObservableCollection<ObservableCollection<DataItem>>()
                   {
                       GenerateData(10, 50),
                       GenerateData(100, 300),
                   };
            }

            private ObservableCollection<DataItem> GenerateData(int valueRangeStart, int valueRangeEnd)
            {
                var result = new ObservableCollection<DataItem>();
                var startDate = new DateTime(2018, 4, 10);
                for (int i = 0; i < 21; i++)
                {
                    result.Add(new DataItem() { Category = "Category " + i, Value = r.Next(valueRangeStart, valueRangeEnd) });
                }
                return result;
            }
        }
        // << radchartview-features-labels-custom-series-labels-strategy-example_2_defining_view_models-cs



        // >> radchartview-features-labels-custom-series-labels-strategy-example_4_setting_datacontext_of_the_window-xaml
        public void SetDataContext()
        {
            this.DataContext = new MainViewModel();
        }
        // << radchartview-features-labels-custom-series-labels-strategy-example_4_setting_datacontext_of_the_window-xaml
    }


    // >> radchartview-features-labels-custom-series-labels-strategy-example_5_creating_custom_chartserieslabelstrategy-cs
    public class PercentageLabelStrategy : ChartSeriesLabelStrategy
    {
        public override LabelStrategyOptions Options
        {
            get { return LabelStrategyOptions.Content; }
        }

        public override object GetLabelContent(DataPoint point, int labelIndex)
        {
            CategoricalDataPoint dataPoint = (CategoricalDataPoint)point;
            ChartSeries series = (ChartSeries)point.Presenter;
            RadCartesianChart chart = (RadCartesianChart)series.Chart;

            double sum = 0;
            foreach (BarSeries barSeries in chart.Series)
            {
                foreach (CategoricalDataPoint dp in barSeries.DataPoints)
                {
                    if (object.Equals(dp.Category, dataPoint.Category))
                    {
                        sum += dp.Value.Value;
                        break;
                    }
                }
            }

            string finalContent = point.Label.ToString();
            var categoricalPoint = point as CategoricalDataPoint;
            if (categoricalPoint != null)
            {
                var percentageResult = (categoricalPoint.Value / sum);
                finalContent = string.Format("{0:P0}", percentageResult);
            }
            return finalContent;
        }
    }
    // << radchartview-features-labels-custom-series-labels-strategy-example_5_creating_custom_chartserieslabelstrategy-cs
}