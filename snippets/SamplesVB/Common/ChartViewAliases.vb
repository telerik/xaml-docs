' Shared alias/facade classes for documentation code snippets.
'
' Telerik.Windows.Controls.Chart.dll (RadChartView) and Telerik.Windows.Controls.DataVisualization.dll
' (RadSparkline) both register a type named "ScatterDataPoint" under the same merged XML namespace
' (http://schemas.telerik.com/2008/xaml/presentation, i.e. the "telerik:" prefix). The Sparkline one
' resolves first and exposes a read-only XValue/YValue, which breaks RadChartView samples that set
' XValue/YValue from XAML.
'
' These subclasses re-expose the RadChartView members under a single, unambiguous CLR namespace. A
' XAML file can override its "xmlns:telerik" declaration (on an element OUTSIDE any snippet marker,
' e.g. the root Window tag) to point here instead of the Telerik schema URI, so every "telerik:" tag
' in that file resolves through this namespace without needing any changes inside snippet markers.
Namespace WpfApplication.SamplesCS.ChartViewAliases
    Public Class RadCartesianChart
        Inherits Telerik.Windows.Controls.RadCartesianChart
    End Class

    Public Class LinearAxis
        Inherits Telerik.Windows.Controls.ChartView.LinearAxis
    End Class

    Public Class LogarithmicAxis
        Inherits Telerik.Windows.Controls.ChartView.LogarithmicAxis
    End Class

    Public Class ScatterPointSeries
        Inherits Telerik.Windows.Controls.ChartView.ScatterPointSeries
    End Class

    Public Class ScatterLineSeries
        Inherits Telerik.Windows.Controls.ChartView.ScatterLineSeries
    End Class

    Public Class ScatterAreaSeries
        Inherits Telerik.Windows.Controls.ChartView.ScatterAreaSeries
    End Class

    Public Class ScatterSplineAreaSeries
        Inherits Telerik.Windows.Controls.ChartView.ScatterSplineAreaSeries
    End Class

    Public Class ScatterDataPoint
        Inherits Telerik.Charting.ScatterDataPoint
    End Class
End Namespace
