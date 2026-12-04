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
    public partial class FeaturesLabelsLabelConnectors : Window
    {
        public FeaturesLabelsLabelConnectors()
        {
            this.InitializeComponent();
        }
    }

    // >> radchartview-features-labels-label-connectors-example_2_overriding_getlabelconnector_method-cs
    public class CustomFunnelSeries : FunnelSeries
    {
        protected override List<Point> GetLabelConnector(ChartSeriesLabelPositionInfo info)
        {
            var newPoints = new List<Point>();
            var dataPoint = info.DataPoint as FunnelDataPoint;
            var funnelBottomRightPoint = dataPoint.Points[2];

            var middlePoint = new Point(info.DefaultLayoutSlot.X, funnelBottomRightPoint.Y);
            var bottomCenterPoint = GetCenterPoint(middlePoint, funnelBottomRightPoint);

            var funnelMiddleCenter = GetCenterPoint(dataPoint.Points[2], dataPoint.Points[1]);
            var lastPoint = new Point(info.DefaultLayoutSlot.X, info.DefaultLayoutSlot.Center.Y);

            newPoints.Add(new Point(funnelBottomRightPoint.X, funnelBottomRightPoint.Y - 1));
            newPoints.Add(bottomCenterPoint);
            newPoints.Add(new Point(bottomCenterPoint.X, funnelMiddleCenter.Y));
            newPoints.Add(lastPoint);

            return newPoints;
        }

        private Point GetCenterPoint(Point pointOne, Point pointTwo)
        {
            var result = new List<Point>();
            double x = (Math.Max(pointOne.X, pointTwo.X) - Math.Min(pointOne.X, pointTwo.X)) / 2 + Math.Min(pointOne.X, pointTwo.X);
            double y = (Math.Max(pointOne.Y, pointTwo.Y) - Math.Min(pointOne.Y, pointTwo.Y)) / 2 + Math.Min(pointOne.Y, pointTwo.Y);
            var middlePoint = new Point(x, y);
            return middlePoint;
        }
    }
    // << radchartview-features-labels-label-connectors-example_2_overriding_getlabelconnector_method-cs

    // >> radchartview-features-labels-label-connectors-example_3_specifying_customfunnelseries_in_xaml-cs
    public class DataPointToBrushConverter : IValueConverter
    {
        public object Convert(object value, System.Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            Telerik.Charting.DataPoint dp = value as Telerik.Charting.DataPoint;
            if (dp == null)
            {
                return null;
            }
            var series = (Telerik.Windows.Controls.ChartView.ChartSeries)dp.Presenter;
            return series.Chart.Palette.GlobalEntries[dp.Index].Fill;
        }

        public object ConvertBack(object value, System.Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new System.NotImplementedException();
        }
    }
    // << radchartview-features-labels-label-connectors-example_3_specifying_customfunnelseries_in_xaml-cs
}