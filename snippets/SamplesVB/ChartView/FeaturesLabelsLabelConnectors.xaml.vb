Imports System
Imports Telerik.Charting
Imports System.Windows
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Windows.Data
Imports Telerik.Windows.Controls.ChartView

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class FeaturesLabelsLabelConnectors
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> radchartview-features-labels-label-connectors-example_2_overriding_getlabelconnector_method-vb
    Public Class CustomFunnelSeries
        Inherits FunnelSeries
        Protected Overrides Function GetLabelConnector(info As ChartSeriesLabelPositionInfo) As List(Of Point)
            Dim newPoints = New List(Of Point)()
            Dim dataPoint = TryCast(info.DataPoint, FunnelDataPoint)
            Dim funnelBottomRightPoint = dataPoint.Points(2)

            Dim middlePoint = New Point(info.DefaultLayoutSlot.X, funnelBottomRightPoint.Y)
            Dim bottomCenterPoint = GetCenterPoint(middlePoint, funnelBottomRightPoint)

            Dim funnelMiddleCenter = GetCenterPoint(dataPoint.Points(2), dataPoint.Points(1))
            Dim lastPoint = New Point(info.DefaultLayoutSlot.X, info.DefaultLayoutSlot.Center.Y)

            newPoints.Add(New Point(funnelBottomRightPoint.X, funnelBottomRightPoint.Y - 1))
            newPoints.Add(bottomCenterPoint)
            newPoints.Add(New Point(bottomCenterPoint.X, funnelMiddleCenter.Y))
            newPoints.Add(lastPoint)

            Return newPoints
        End Function

        Private Function GetCenterPoint(pointOne As Point, pointTwo As Point) As Point
            Dim result = New List(Of Point)()
            Dim x = (Math.Max(pointOne.X, pointTwo.X) - Math.Min(pointOne.X, pointTwo.X)) / 2 + Math.Min(pointOne.X, pointTwo.X)
            Dim y = (Math.Max(pointOne.Y, pointTwo.Y) - Math.Min(pointOne.Y, pointTwo.Y)) / 2 + Math.Min(pointOne.Y, pointTwo.Y)
            Dim middlePoint = New Point(x, y)
            Return middlePoint
        End Function
    End Class
    ' << radchartview-features-labels-label-connectors-example_2_overriding_getlabelconnector_method-vb

    ' >> radchartview-features-labels-label-connectors-example_3_specifying_customfunnelseries_in_xaml-vb
    Public Class DataPointToBrushConverter
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            Dim dp As DataPoint = TryCast(value, DataPoint)
            If dp Is Nothing Then
                Return Nothing
            End If
            Dim series = CType(dp.Presenter, ChartSeries)
            Return series.Chart.Palette.GlobalEntries(dp.Index).Fill
        End Function

        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class
    ' << radchartview-features-labels-label-connectors-example_3_specifying_customfunnelseries_in_xaml-vb
End Namespace
