using System;
using Telerik.Charting;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class FeaturesLabelsLabelDefinition : Window
    {
        public FeaturesLabelsLabelDefinition()
        {
            this.InitializeComponent();
        }
        // >> radchartview-features-labels-label-definition-example_10_implement_the_seriescreated_event_handler-cs
        private void ChartSeriesProvider_SeriesCreated(object sender, Telerik.Windows.Controls.ChartView.ChartSeriesCreatedEventArgs e)
        {
            var labelDefinition = new ChartSeriesLabelDefinition()
            {
                Binding = new PropertyNameDataPointBinding("Value"),
                VerticalAlignment = VerticalAlignment.Top,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 10),
            };
            e.Series.LabelDefinitions.Add(labelDefinition);
        }
        // << radchartview-features-labels-label-definition-example_10_implement_the_seriescreated_event_handler-cs
    }
    // >> radchartview-features-labels-label-definition-example_7_implementing_the_attached_property-cs
    public static class ChartUtilities
    {
        public static readonly DependencyProperty LabelDefinitionProperty =
            DependencyProperty.RegisterAttached(
                "LabelDefinition",
                typeof(ChartSeriesLabelDefinition),
                typeof(ChartUtilities),
                new PropertyMetadata(new ChartSeriesLabelDefinition(), OnLabelDefinitionChanged));

        public static ChartSeriesLabelDefinition GetLabelDefinition(DependencyObject obj)
        {
            return (ChartSeriesLabelDefinition)obj.GetValue(LabelDefinitionProperty);
        }

        public static void SetLabelDefinition(DependencyObject obj, ChartSeriesLabelDefinition value)
        {
            obj.SetValue(LabelDefinitionProperty, value);
        }

        private static void OnLabelDefinitionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var series = (CartesianSeries)d;
            series.LabelDefinitions.Clear();
            if (e.NewValue != null)
            {
                var labelDefinition = (ChartSeriesLabelDefinition)e.NewValue;
                series.LabelDefinitions.Add(labelDefinition);
            }
        }
    }
    // << radchartview-features-labels-label-definition-example_7_implementing_the_attached_property-cs




    class WrapClass
    {
        class MyUserControl2 : UserControl
        {
            // >> radchartview-features-labels-label-definition-example_5_defining_series_model_see_example_2_for_the_plotinfo_definition-cs
            public class SeriesInfo
            {
                public ObservableCollection<PlotInfo> Items { get; set; }
            }
            // << radchartview-features-labels-label-definition-example_5_defining_series_model_see_example_2_for_the_plotinfo_definition-cs
            // >> radchartview-features-labels-label-definition-example_6_populating_the_data-cs
            private static Random r = new Random();
            public MyUserControl2()
            {
                var source = new ObservableCollection<SeriesInfo>();
                for (int s = 0; s < 3; s++)
                {
                    var seriesInfo = new SeriesInfo() { Items = new ObservableCollection<PlotInfo>() };
                    for (int i = 0; i < 5; i++)
                    {
                        var dpValue = r.Next(100, 300);
                        seriesInfo.Items.Add(new PlotInfo() { Category = "C" + i, Value = dpValue });
                    }
                    source.Add(seriesInfo);
                }
                this.DataContext = source;
            }
            // << radchartview-features-labels-label-definition-example_6_populating_the_data-cs
        }
        // >> radchartview-features-labels-label-definition-example_2_defining_data_point_model-cs
        public class PlotInfo
        {
            public string Category { get; set; }
            public double Value { get; set; }
            public string Label { get; set; }
        }
        // << radchartview-features-labels-label-definition-example_2_defining_data_point_model-cs
        class MyUserControl : UserControl
        {
            // >> radchartview-features-labels-label-definition-example_3_populating_with_data-cs
            public MyUserControl()
            {
                var source = new ObservableCollection<PlotInfo>();
                source.Add(new PlotInfo() { Category = "A", Value = 10, Label = "Second Label A" });
                source.Add(new PlotInfo() { Category = "B", Value = 5, Label = "Second Label B" });
                source.Add(new PlotInfo() { Category = "C", Value = 14, Label = "Second Label C" });
                this.DataContext = source;
            }
            // << radchartview-features-labels-label-definition-example_3_populating_with_data-cs
        }
    }
}