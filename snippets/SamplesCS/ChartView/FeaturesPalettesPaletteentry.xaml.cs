using System;
using Telerik.Charting;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class FeaturesPalettesPaletteentry : Window
    {
        BarSeries series;
        public FeaturesPalettesPaletteentry()
        {
            this.InitializeComponent();
            // >> radchartview-features-palettes-paletteentry-example_2_getting_the_palette_entry_of_a_series-cs
            int index = chart.Series.IndexOf(series);
            PaletteEntry? paletteEntry = this.chart.Palette.GetEntry(series, index);
            // << radchartview-features-palettes-paletteentry-example_2_getting_the_palette_entry_of_a_series-cs
        }


    }
}