Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Windows.Controls.Map

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesVisualizationLayerGraphColorizer
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()


            ' >> radmap-features-visualization-layer-graph-colorizer-block_2-vb
            Dim colorizer As GraphColoriser = New GraphColoriser()
            colorizer.ShapeFillCollection.Add(New MapShapeFill() With {
    .Fill = New SolidColorBrush(Colors.Green),
    .Stroke = New SolidColorBrush(Color.FromArgb(&HFF, &HB1, &H94, &H6D)),
    .StrokeThickness = 1
})
            colorizer.ShapeFillCollection.Add(New MapShapeFill() With {
    .Fill = New SolidColorBrush(Colors.Blue),
    .Stroke = New SolidColorBrush(Color.FromArgb(&HFF, &HB1, &H94, &H6D)),
    .StrokeThickness = 1
})
            colorizer.ShapeFillCollection.Add(New MapShapeFill() With {
    .Fill = New SolidColorBrush(Colors.Yellow),
    .Stroke = New SolidColorBrush(Color.FromArgb(&HFF, &HB1, &H94, &H6D)),
    .StrokeThickness = 1
})
            colorizer.ShapeFillCollection.Add(New MapShapeFill() With {
    .Fill = New SolidColorBrush(Colors.Orange),
    .Stroke = New SolidColorBrush(Color.FromArgb(&HFF, &HB1, &H94, &H6D)),
    .StrokeThickness = 1
})
            colorizer.ShapeFillCollection.Add(New MapShapeFill() With {
    .Fill = New SolidColorBrush(Colors.Aqua),
    .Stroke = New SolidColorBrush(Color.FromArgb(&HFF, &HB1, &H94, &H6D)),
    .StrokeThickness = 1
})

            colorizer.HighlightFillCollection.Add(New MapShapeFill() With {
    .Fill = New SolidColorBrush(Colors.Red),
    .Stroke = New SolidColorBrush(Color.FromArgb(&HFF, &HB1, &H94, &H6D)),
    .StrokeThickness = 1
})

            Me.visualizationLayer.Colorizer = colorizer
            ' << radmap-features-visualization-layer-graph-colorizer-block_2-vb
        End Sub
    End Class
End Namespace
