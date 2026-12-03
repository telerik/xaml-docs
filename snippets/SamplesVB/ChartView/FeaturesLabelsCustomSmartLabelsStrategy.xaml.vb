Imports System
Imports Telerik.Charting
Imports System.Windows
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.ChartView

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class FeaturesLabelsCustomSmartLabelsStrategy
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Public Class CustomSmartLabelStrategy
            Inherits ChartSmartLabelsStrategyBase

        End Class

        ' >> radchartview-features-labels-custom-smart-labels-strategy-example_1_defining_view_models-vb
        Public Class PlotInfo
            Public Property XCat As String
            Public Property YVal As Double
        End Class
        Public Class MainViewModel
            Public Property Data As ObservableCollection(Of PlotInfo)
            Private rnd As Random = New Random()
            Public Sub New()
                Data = New ObservableCollection(Of PlotInfo)()
                For i = 0 To 99
                    Dim dataPoint As PlotInfo = New PlotInfo()
                    dataPoint.XCat = "x" & i.ToString()
                    dataPoint.YVal = rnd.Next(20, 50)
                    Data.Add(dataPoint)
                Next
            End Sub
        End Class
        ' << radchartview-features-labels-custom-smart-labels-strategy-example_1_defining_view_models-vb


        Friend Class WrapperClass
            Private chart As RadCartesianChart
            Private DataContext As Object

            ' >> radchartview-features-labels-custom-smart-labels-strategy-example_4_setting_the_customsmartlabelstrategy-vb
            Public Sub SetDataContext()
                DataContext = New MainViewModel()
                chart.SmartLabelsStrategy = New CustomSmartLabelStrategy()
            End Sub
            ' << radchartview-features-labels-custom-smart-labels-strategy-example_4_setting_the_customsmartlabelstrategy-vb
        End Class


        ' >> radchartview-features-labels-custom-smart-labels-strategy-example_3_defining_radcartesianchart_in_xaml-xaml
        Public Partial Class MainWindow
            Inherits Window
            Public Sub SetWindowDataContext()
                DataContext = New MainViewModel()
            End Sub
        End Class
        ' << radchartview-features-labels-custom-smart-labels-strategy-example_3_defining_radcartesianchart_in_xaml-xaml
    End Class
    ' >> radchartview-features-labels-custom-smart-labels-strategy-example_1_defininig_custom_smart_label_strategy_class-vb
    Public Class CustomSmartLabelStrategy
        Inherits ChartSmartLabelsStrategyBase
        Protected Overrides Sub CalculateLabelsPositions(plotAreaClip As RadRect, labelPositionInfos As ReadOnlyCollection(Of ChartSeriesLabelPositionInfo))
            MyBase.CalculateLabelsPositions(plotAreaClip, labelPositionInfos)
        End Sub
    End Class
    ' << radchartview-features-labels-custom-smart-labels-strategy-example_1_defininig_custom_smart_label_strategy_class-vb

    Friend Class WrapperClass3
        ' >> radchartview-features-labels-custom-smart-labels-strategy-example_4_creating_custom_chartsmartlabelsstrategybase-vb
        Public Class CustomSmartLabelStrategy
            Inherits ChartSmartLabelsStrategyBase
            Protected Overrides Sub CalculateLabelsPositions(plotAreaClip As RadRect, labelPositionInfos As ReadOnlyCollection(Of ChartSeriesLabelPositionInfo))
                If labelPositionInfos.Count = 0 Then
                    Return
                End If

                Dim firstSeries As LineSeries = TryCast(labelPositionInfos(0).DataPoint.Presenter, LineSeries)

                For i = 0 To labelPositionInfos.Count - 1
                    Dim label = labelPositionInfos(i)
                    Dim index = label.DataPoint.CollectionIndex

                    Dim finalSlot = label.DefaultLayoutSlot
                    For Each slot In GetSlots(label.DataPoint.LayoutSlot, label.DefaultLayoutSlot, plotAreaClip)
                        finalSlot = AlignToPlotArea(slot, plotAreaClip)
                        If Not IntersectsPreviousLabels(finalSlot, labelPositionInfos, i) AndAlso Not IntersectsPointMarks(finalSlot, labelPositionInfos) Then
                            Exit For
                        End If
                    Next
                    If i + 1 = labelPositionInfos.Count Then
                        finalSlot.X -= 40
                        finalSlot.Y += 20
                        labelPositionInfos(i).FinalLayoutSlot = finalSlot
                    Else
                        labelPositionInfos(i).FinalLayoutSlot = finalSlot
                    End If
                Next
            End Sub

            Private Shared Function AlignToPlotArea(slot As RadRect, plotAreaClip As RadRect) As RadRect
                slot.X = Math.Min(slot.X, plotAreaClip.Right - slot.Width)
                slot.X = Math.Max(slot.X, plotAreaClip.X)
                slot.Y = Math.Min(slot.Y, plotAreaClip.Bottom - slot.Height)
                slot.Y = Math.Max(slot.Y, plotAreaClip.Y)
                slot.Y -= 10
                slot.X += 25
                Return slot
            End Function

            Private Function IntersectsPreviousLabels(slot As RadRect, labelPositionInfos As ReadOnlyCollection(Of ChartSeriesLabelPositionInfo), index As Integer) As Boolean
                For i = index - 1 To 0 Step -1
                    If slot.IntersectsWith(labelPositionInfos(i).FinalLayoutSlot) Then Return True
                Next
                Return False
            End Function

            Private Function IntersectsPointMarks(slot As RadRect, labelPositionInfos As ReadOnlyCollection(Of ChartSeriesLabelPositionInfo)) As Boolean
                For i = 0 To labelPositionInfos.Count - 1
                    Dim pointMark = labelPositionInfos(i).DataPoint.LayoutSlot
                    pointMark.Width = Math.Max(1, pointMark.Width)
                    pointMark.Height = Math.Max(1, pointMark.Width)

                    If slot.IntersectsWith(pointMark) Then Return True
                Next
                Return False
            End Function

            Private Iterator Function GetSlots(pointMark As RadRect, label As RadRect, plotAreaClip As RadRect) As IEnumerable(Of RadRect)
                Dim offset = -label.Height - 3
                Dim [step] = 1

                Dim i = 0

                While True
                    Dim top = pointMark.Center.Y + offset + i * [step]
                    If top > plotAreaClip.Bottom OrElse top < plotAreaClip.Y Then
                        Exit While
                    End If

                    Yield New RadRect(pointMark.Center.X - label.Width / 2, top, label.Width, label.Height)
                    i += 1
                End While

                i = 0

                While True
                    Dim top = pointMark.Center.Y + offset + i * [step]
                    If top > plotAreaClip.Bottom OrElse top < plotAreaClip.Y Then
                        Exit While
                    End If

                    Yield New RadRect(pointMark.Center.X - label.Width / 2, top, label.Width, label.Height)
                    i += 1
                End While
                Yield label
            End Function
        End Class
        ' << radchartview-features-labels-custom-smart-labels-strategy-example_4_creating_custom_chartsmartlabelsstrategybase-vb
    End Class
End Namespace
