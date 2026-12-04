Imports Telerik.Charting
Imports System.Windows
Imports System.Collections.Generic
Imports Telerik.Windows.Controls
Imports System.Windows.Media
Imports System.Windows.Controls
Imports Telerik.Windows.Controls.ChartView

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class StylesAndTemplatesCustomizingScatterPoints
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub





    End Class

    ' >> radchartview-styles-and-templates-customizing-scatter-points-block_2-vb
    Public Class ViewModel
        Inherits ViewModelBase
        Private dataField As List(Of ChartData)

        Public Sub New()
            Data = GetData()
        End Sub

        Public Property Data As List(Of ChartData)
            Get
                Return dataField
            End Get
            Set(value As List(Of ChartData))
                If dataField IsNot value Then
                    dataField = value
                    OnPropertyChanged("Data")
                End If
            End Set
        End Property

        Private Function GetData() As List(Of ChartData)
            Dim data As List(Of ChartData) = New List(Of ChartData)()
            data.Add(New ChartData(0.1, 100))
            data.Add(New ChartData(0.1, 101))
            data.Add(New ChartData(11, 106))
            data.Add(New ChartData(101, 104))
            data.Add(New ChartData(101, 108))

            Return data
        End Function
    End Class
    ' << radchartview-styles-and-templates-customizing-scatter-points-block_2-vb


    ' >> radchartview-styles-and-templates-customizing-scatter-points-block_1-vb
    Public Class ChartData
        Private ReadOnly Red As Brush = New SolidColorBrush(Colors.Red)
        Private ReadOnly Orange As Brush = New SolidColorBrush(Colors.Orange)
        Private ReadOnly Green As Brush = New SolidColorBrush(Colors.Green)

        Public Sub New(x As Double, y As Double)
            XValue = x
            YValue = y
        End Sub

        Public Property XValue As Double
        Public Property YValue As Double

        Public ReadOnly Property Brush As Brush
            Get
                If YValue < 102 Then
                    Return Red
                ElseIf YValue < 105 Then
                    Return Orange
                Else
                    Return Green
                End If
            End Get
        End Property
    End Class
    ' << radchartview-styles-and-templates-customizing-scatter-points-block_1-vb



    ' >> radchartview-styles-and-templates-customizing-scatter-points-block_5-vb
    Public Class ScatterPointTemplateSelector
        Inherits DataTemplateSelector
        Public Overrides Function SelectTemplate(item As Object, container As DependencyObject) As DataTemplate
            Dim scatterPoint = CType(item, ScatterDataPoint)
            Dim itemIndex = scatterPoint.Index
            Dim series = TryCast(container, ScatterPointSeries)
            Dim dataPoint = series.DataPoints(itemIndex)
            Dim chart = series.GetVisualParent(Of RadCartesianChart)()
            If dataPoint.YValue > 105 Then
                Return TryCast(chart.Resources("ellipseTemplate"), DataTemplate)
            Else
                Return TryCast(chart.Resources("rectangleTemplate"), DataTemplate)
            End If
        End Function
    End Class
    ' << radchartview-styles-and-templates-customizing-scatter-points-block_5-vb
End Namespace
