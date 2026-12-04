// Shared alias/facade classes for documentation code snippets.
//
// Telerik.Windows.Controls.Chart.dll (RadChartView) and Telerik.Windows.Controls.DataVisualization.dll
// (RadSparkline) both register a type named "ScatterDataPoint" under the same merged XML namespace
// (http://schemas.telerik.com/2008/xaml/presentation, i.e. the "telerik:" prefix). The Sparkline one
// resolves first and exposes a read-only XValue/YValue, which breaks RadChartView samples that set
// XValue/YValue from XAML.
//
// These subclasses re-expose the RadChartView members under a single, unambiguous CLR namespace. A
// XAML file can override its "xmlns:telerik" declaration (on an element OUTSIDE any snippet marker,
// e.g. the root Window tag) to point here instead of the Telerik schema URI, so every "telerik:" tag
// in that file resolves through this namespace without needing any changes inside snippet markers.
namespace WpfApplication.SamplesCS.ChartViewAliases
{
    public class RadCartesianChart : Telerik.Windows.Controls.RadCartesianChart
    {
    }

    public class LinearAxis : Telerik.Windows.Controls.ChartView.LinearAxis
    {
    }

    public class LogarithmicAxis : Telerik.Windows.Controls.ChartView.LogarithmicAxis
    {
    }

    public class ScatterPointSeries : Telerik.Windows.Controls.ChartView.ScatterPointSeries
    {
    }

    public class ScatterLineSeries : Telerik.Windows.Controls.ChartView.ScatterLineSeries
    {
    }

    public class ScatterAreaSeries : Telerik.Windows.Controls.ChartView.ScatterAreaSeries
    {
    }

    public class ScatterSplineAreaSeries : Telerik.Windows.Controls.ChartView.ScatterSplineAreaSeries
    {
    }

    public class ScatterDataPoint : Telerik.Charting.ScatterDataPoint
    {
    }
}
