using System;
using Telerik.Charting;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls;
using Telerik.Windows.Data;
using Telerik.Windows.Controls.ChartView;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class PopulatingWithDataChartdatasource : Window
    {
        public PopulatingWithDataChartdatasource()
        {
            this.InitializeComponent();


        }

        // >> radchartview-populating-with-data-chartdatasource-example_3_creating_the_models-cs
        public class SimpleViewModel : DependencyObject
        {
            Random r = new Random();
            /// <summary>
            /// Identifies the <see cref="Data"/> dependency property.
            /// </summary>
            public static readonly DependencyProperty DataProperty = DependencyProperty.Register("Data",
                typeof(ObservableCollection<SalesInfo>),
                typeof(SimpleViewModel),
                new PropertyMetadata(null));

            public RadObservableCollection<SalesInfo> Data
            {
                get
                {
                    return (RadObservableCollection<SalesInfo>)this.GetValue(DataProperty);
                }
                set
                {
                    this.SetValue(DataProperty, value);
                }
            }

            public SimpleViewModel()
            {
                var data = new RadObservableCollection<SalesInfo>();

                DateTime startDate = new DateTime(2013, 5, 1);

                for (int i = 0; i < 20; i += 1)
                {
                    data.Add(new SalesInfo() { Time = startDate.AddDays(i), Value = i });
                }

                this.Data = data;
            }
        }

        public class SalesInfo
        {
            public DateTime Time { get; set; }
            public int Value { get; set; }
        }
        // << radchartview-populating-with-data-chartdatasource-example_3_creating_the_models-cs


        private void ChartTrackBallBehavior_TrackInfoUpdated(object sender, TrackBallInfoEventArgs e)
        {
            foreach (DataPointInfo info in e.Context.DataPointInfos)
            {
                DataPoint dataPoint = info.DataPoint;

                // >> radchartview-populating-with-data-chartdatasource-example_6_getting_data_item_from_the_sampling_result-cs
                DataPointSamplingInfo samplingInfo = (DataPointSamplingInfo)dataPoint.DataItem;
                object dataItem = samplingInfo[0];
                // << radchartview-populating-with-data-chartdatasource-example_6_getting_data_item_from_the_sampling_result-cs
            }


        }

    }
    // >> radchartview-populating-with-data-chartdatasource-example_5_create_custom_series_and_override_its_aggregate_function-cs
    public class MyBarSeries : BarSeries
    {
        protected override ChartAggregateFunction GetValueAggregateFunction()
        {
            return new ChartMinFunction();
        }
    }
    // << radchartview-populating-with-data-chartdatasource-example_5_create_custom_series_and_override_its_aggregate_function-cs



}