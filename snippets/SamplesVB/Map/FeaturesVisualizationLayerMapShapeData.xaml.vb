Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Windows.Controls.Map

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesVisualizationLayerMapShapeData
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radmap-features-visualization-layer-map-shape-data-block_2-vb
            Dim ellipse As EllipseData = New EllipseData() With {
    .Location = New Location(43.4457539183824, 23.2927663758679),
    .Height = 0.5,
    .Width = 0.5,
                    .ShapeFill = New MapShapeFill() With {
        .Fill = New SolidColorBrush(Color.FromArgb(127, 0, 240, 255)),
        .Stroke = New SolidColorBrush(Colors.Red),
        .StrokeThickness = 2
    }
}

            Me.visualizationLayer.Items.Add(ellipse)
            ' << radmap-features-visualization-layer-map-shape-data-block_2-vb
        End Sub


        Private Sub Test5()
            ' >> radmap-features-visualization-layer-map-shape-data-block_4-vb
            Dim line As LineData = New LineData() With {
    .Point1 = New Location(42.6957539183824, 23.3327663758679),
    .Point2 = New Location(42.1429369264591, 24.7498095849434),
                    .ShapeFill = New MapShapeFill() With {
        .Stroke = New SolidColorBrush(Colors.Red),
        .StrokeThickness = 2
    }
}

            Me.visualizationLayer.Items.Add(line)
            ' << radmap-features-visualization-layer-map-shape-data-block_4-vb
        End Sub
        Private Sub Test4()

            ' >> radmap-features-visualization-layer-map-shape-data-block_6-vb
            Dim path As PathData = New PathData() With {
                    .ShapeFill = New MapShapeFill() With {
        .Fill = New SolidColorBrush(Color.FromArgb(127, 0, 240, 255)),
        .Stroke = New SolidColorBrush(Colors.Red),
        .StrokeThickness = 2
    }
}

            Dim geometry As PathGeometryData = New PathGeometryData()

            Dim figure As PathFigureData = New PathFigureData() With {
    .IsClosed = True,
    .StartPoint = New Location(44.6957539183824, 23.3327663758679)
}

            Dim segment As LineSegmentData = New LineSegmentData() With {
    .Point = New Location(44.1429369264591, 24.7498095849434)
}
            figure.Segments.Add(segment)

            segment = New LineSegmentData() With {
    .Point = New Location(44.5131732087098, 27.4611884843576)
}
            figure.Segments.Add(segment)

            segment = New LineSegmentData() With {
    .Point = New Location(45.2073941930888, 27.9275176988258)
}
            figure.Segments.Add(segment)

            segment = New LineSegmentData() With {
    .Point = New Location(45.1957539183824, 23.5427663758679)
}
            figure.Segments.Add(segment)

            geometry.Figures.Add(figure)
            path.Data = geometry

            Me.visualizationLayer.Items.Add(path)
            ' << radmap-features-visualization-layer-map-shape-data-block_6-vb
        End Sub
        Private Sub Test3()
            ' >> radmap-features-visualization-layer-map-shape-data-block_8-vb
            Dim combinedData As CombinedGeometryData = New CombinedGeometryData() With {
                .CombineMode = GeometryCombineMode.Xor
            }
            combinedData.Geometry1 = New EllipseGeometryData() With {
    .Center = New Location(43.1957539183824, 23.5427663758679),
    .RadiusX = 0.4,
    .RadiusY = 0.4
}

            combinedData.Geometry2 = New EllipseGeometryData() With {
    .Center = New Location(42.6957539183824, 23.3327663758679),
    .RadiusX = 0.4,
    .RadiusY = 0.4
}

            Dim path As PathData = New PathData()
            path.ShapeFill = New MapShapeFill() With {
    .Fill = New SolidColorBrush(Color.FromArgb(127, 0, 240, 255)),
    .Stroke = New SolidColorBrush(Colors.Red),
    .StrokeThickness = 1
}
            path.Data = combinedData

            Me.visualizationLayer.Items.Add(path)
            ' << radmap-features-visualization-layer-map-shape-data-block_8-vb
        End Sub

        Private Sub Test2()
            ' >> radmap-features-visualization-layer-map-shape-data-block_10-vb
            Dim polygon As PolygonData = New PolygonData() With {
                    .ShapeFill = New MapShapeFill() With {
        .Fill = New SolidColorBrush(Color.FromArgb(127, 0, 240, 255)),
        .Stroke = New SolidColorBrush(Colors.Red),
        .StrokeThickness = 2
    }
}

            Dim points As LocationCollection = New LocationCollection()
            points.Add(New Location(48, -104))
            points.Add(New Location(48, -108))
            points.Add(New Location(52, -108))
            points.Add(New Location(52, -104))

            polygon.Points = points

            Me.visualizationLayer.Items.Add(polygon)
            ' << radmap-features-visualization-layer-map-shape-data-block_10-vb
        End Sub

        Private Sub Test1()
            ' >> radmap-features-visualization-layer-map-shape-data-block_12-vb
            Dim polyline As PolylineData = New PolylineData() With {
                    .ShapeFill = New MapShapeFill() With {
        .Stroke = New SolidColorBrush(Colors.Red),
        .StrokeThickness = 2
    }
}

            Dim points As LocationCollection = New LocationCollection()
            points.Add(New Location(44.6957539183824, 23.3327663758679))
            points.Add(New Location(44.1429369264591, 24.7498095849434))
            points.Add(New Location(44.5131732087098, 27.4611884843576))
            points.Add(New Location(45.2073941930888, 27.9275176988258))

            polyline.Points = points

            Me.visualizationLayer.Items.Add(polyline)
            ' << radmap-features-visualization-layer-map-shape-data-block_12-vb
        End Sub
        Private Sub Test6()
            ' >> radmap-features-visualization-layer-map-shape-data-block_14-vb
            Dim rect As RectangleData = New RectangleData() With {
    .Location = New Location(43.4457539183824, 23.2927663758679),
    .Height = 0.5,
    .Width = 0.5,
    .RadiusX = 0.05,
    .RadiusY = 0.05,
                    .ShapeFill = New MapShapeFill() With {
        .Fill = New SolidColorBrush(Color.FromArgb(127, 0, 240, 255)),
        .Stroke = New SolidColorBrush(Colors.Red),
        .StrokeThickness = 2
    }
}

            Me.visualizationLayer.Items.Add(rect)
            ' << radmap-features-visualization-layer-map-shape-data-block_14-vb
        End Sub
    End Class
End Namespace
