using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Pivot.Core;
using System.Windows.Data;
using Telerik.Windows.Controls.ChartView;
using System;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class FeaturesRadchartviewIntegration : Window
    {
        LocalDataSourceProvider DataProvider = new LocalDataSourceProvider();
        public FeaturesRadchartviewIntegration()
        {
            this.InitializeComponent();
            // >> radpivotgrid-features-radchartview-integration-block_2-cs
            var chartViewModel = new PivotChartViewModel();
            chartViewModel.DataProvider = this.DataProvider;
            this.DataContext = chartViewModel;
            // << radpivotgrid-features-radchartview-integration-block_2-cs
        }



        // >> radpivotgrid-features-radchartview-integration-block_5-cs
        public class SeriesSourceNameToSeriesLegendSettigsConverter : IValueConverter
        {
            public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
            {
                return new SeriesLegendSettings()
                {
                    Title = value.ToString()
                };
            }

            public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
            {
                throw new NotImplementedException();
            }
        }
        // << radpivotgrid-features-radchartview-integration-block_5-cs

    }
}