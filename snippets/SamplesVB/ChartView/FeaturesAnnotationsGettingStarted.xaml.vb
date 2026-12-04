Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.ChartView

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class FeaturesAnnotationsGettingStarted
        Inherits Window
        Private polarChart As RadPolarChart
        Public Sub New()
            Me.InitializeComponent()
            ' >> radchartview-features-annotations-getting-started-block_2-vb
            Me.cartesianChart.Annotations.Add(New CartesianGridLineAnnotation With {
.Axis = Me.cartesianChart.VerticalAxis,
.Value = 6,
.Stroke = New SolidColorBrush(Colors.Red),
.StrokeThickness = 1
})
            Me.cartesianChart.Annotations.Add(New CartesianGridLineAnnotation With {
.Axis = Me.cartesianChart.HorizontalAxis,
.Value = 2.8,
.Stroke = New SolidColorBrush(Colors.Blue),
.StrokeThickness = 1
})
            ' << radchartview-features-annotations-getting-started-block_2-vb

            ' >> radchartview-features-annotations-getting-started-block_4-vb
            polarChart.Annotations.Add(New PolarAxisGridLineAnnotation With {
.Value = 2,
.Stroke = New SolidColorBrush(Colors.Red)
})
            polarChart.Annotations.Add(New PolarAxisGridLineAnnotation With {
.Value = 7,
.Stroke = New SolidColorBrush(Colors.LightGreen)
})
            polarChart.Annotations.Add(New PolarAxisGridLineAnnotation With {
.Value = 8,
.Stroke = New SolidColorBrush(Colors.LightBlue)
})
            ' << radchartview-features-annotations-getting-started-block_4-vb
        End Sub


    End Class
End Namespace
