Imports System
Imports System.Windows
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Windows.Data
Imports Telerik.Windows.Controls
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class FeaturesBehaviorsTooltip
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub


    End Class
    ' >> radchartview-features-behaviors-tooltip-example_8_converters_implementation-vb
    Public Class QuarterToVisibilityConverter
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            If value Is Nothing Then
                Return Visibility.Collapsed
            End If

            Return Visibility.Visible
        End Function
        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class
    Public Class ProfitToBrushConverter
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            Dim profitDifference As Double = value
            If profitDifference < 0 Then
                Return New SolidColorBrush(Colors.Red)
            End If
            If profitDifference > 0 Then
                Return New SolidColorBrush(Colors.Green)
            End If
            Return New SolidColorBrush(Colors.Green)
        End Function
        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class
    ' << radchartview-features-behaviors-tooltip-example_8_converters_implementation-vb
    Public Partial Class MyPage
        Private chart As RadCartesianChart = New RadCartesianChart()

        ' >> radchartview-features-behaviors-tooltip-example_4_populating_and_setting_the_data-vb
        Public Sub New()
            Dim items As List(Of ProfitDifferenceContext) = CreateItems()
            chart.Series(0).ItemsSource = items
        End Sub

        Private Function CreateItems() As List(Of ProfitDifferenceContext)
            Dim items As List(Of ProfitDifferenceContext) = New List(Of ProfitDifferenceContext)()
            Dim r As Random = New Random()
            Const itemsCount = 4
            For i = 0 To itemsCount - 1
                Dim profitDiffContext As ProfitDifferenceContext = New ProfitDifferenceContext() With {
    .Quarter = String.Format("Q{0}", i + 1),
    .Profit = r.Next(1, 20)
}
                items.Add(profitDiffContext)
            Next
            For i = 0 To itemsCount - 1
                Dim profitDiffContext = items(i)
                If i > 0 Then
                    Dim prevPoint = items(i - 1)
                    profitDiffContext.PreviousDifference = profitDiffContext.Profit - prevPoint.Profit
                    profitDiffContext.PreviousQuarter = prevPoint.Quarter
                End If
                If i < itemsCount - 1 Then
                    Dim nextPoint = items(i + 1)
                    profitDiffContext.NextDifference = nextPoint.Profit - nextPoint.Profit
                    profitDiffContext.NextQuarter = nextPoint.Quarter
                End If
            Next
            Return items
        End Function
        ' << radchartview-features-behaviors-tooltip-example_4_populating_and_setting_the_data-vb
    End Class

    ' >> radchartview-features-behaviors-tooltip-example_3_defining_the_data_model-vb
    Public Class ProfitDifferenceContext
        Public Property Quarter As String
        Public Property Profit As Double
        Public Property PreviousQuarter As Object
        Public Property PreviousDifference As Double
        Public Property NextQuarter As Object
        Public Property NextDifference As Double
    End Class
    ' << radchartview-features-behaviors-tooltip-example_3_defining_the_data_model-vb
End Namespace
