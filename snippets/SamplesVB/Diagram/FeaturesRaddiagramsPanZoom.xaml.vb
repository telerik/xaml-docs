Imports System.Windows
Imports System.Collections.Generic
Imports System.Linq
Imports Telerik.Windows.Controls.Diagrams
Imports Telerik.Windows.Diagrams.Core

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class FeaturesRaddiagramsPanZoom
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> raddiagram-features-raddiagrams-pan-zoom-block_2-vb
            DiagramConstants.MinimumZoom = 0.2
            DiagramConstants.MaximumZoom = 10
            ' << raddiagram-features-raddiagrams-pan-zoom-block_2-vb
        End Sub



        ' >> raddiagram-features-raddiagrams-pan-zoom-block_3-vb
        'zoom in with a factor of 0.67
        Private Sub CustomZoomIn()
            Me.xDiagram.ZoomIn(0.67)
        End Sub
        'zoom out with a factor of 0.67
        Private Sub CustomZoomOut()
            Me.xDiagram.ZoomOut(0.67)
        End Sub
        ' << raddiagram-features-raddiagrams-pan-zoom-block_3-vb

        ' >> raddiagram-features-raddiagrams-pan-zoom-block_4-vb
        'zoom in around the point with coordinates of (125,200)
        Private Sub ZoomIn(sender As Object, e As RoutedEventArgs)
            Me.xDiagram.ZoomIn(Nothing, New Point(125, 200))
        End Sub
        'zoom out around the point with coordinates of (100,125)
        Private Sub ZoomOut(sender As Object, e As RoutedEventArgs)
            Me.xDiagram.ZoomOut(Nothing, New Point(100, 125))
        End Sub
        ' << raddiagram-features-raddiagrams-pan-zoom-block_4-vb

        ' >> raddiagram-features-raddiagrams-pan-zoom-block_5-vb
        'zoom in around the point with coordinates of (125,200) with a zoom factor of 0.67
        Private Sub ZoomIn2(sender As Object, e As RoutedEventArgs)
            Me.xDiagram.ZoomIn(0.67, New Point(125, 200))
        End Sub
        'zoom out around the point with coordinates of (100,125) with a zoom factor of 0.67
        Private Sub ZoomOut2(sender As Object, e As RoutedEventArgs)
            Me.xDiagram.ZoomOut(0.67, New Point(100, 125))
        End Sub
        ' << raddiagram-features-raddiagrams-pan-zoom-block_5-vb

        ' >> raddiagram-features-raddiagrams-pan-zoom-block_8-vb
        Private Sub xDiagram_PreviewZoom(sender As Object, e As DiagramZoomEventArgs)
            Dim delta = e.TargetZoom - e.Zoom
            Dim newZoom = If(delta > 0, e.Zoom * 1.5, e.Zoom / 1.5)

            If DiagramConstants.MinimumZoom <= newZoom AndAlso newZoom <= DiagramConstants.MaximumZoom Then
                e.TargetZoom = newZoom
            Else
                e.Handled = True
            End If
        End Sub
        ' << raddiagram-features-raddiagrams-pan-zoom-block_8-vb

        ' >> raddiagram-features-raddiagrams-pan-zoom-block_10-vb
        Private availableZooms As List(Of Double) = New List(Of Double)() From {
            .1,
            .125,
            .16,
            .2,
            .25,
            .33,
            .5,
            .67,
            1,
            1.5,
            2,
            3,
            4,
            5,
            6,
            8,
            10
        }
        Private Sub xDiagram_PreviewZoom2(sender As Object, e As DiagramZoomEventArgs)
            Dim delta = e.TargetZoom - e.Zoom
            Dim index = availableZooms.IndexOf(e.Zoom)
            Dim newIndex = If(delta > 0, index + 1, index - 1)

            If delta <> 0 AndAlso 0 <= newIndex AndAlso newIndex < availableZooms.Count Then
                e.TargetZoom = availableZooms.ElementAt(newIndex)
            Else
                e.Handled = True
            End If
        End Sub
        ' << raddiagram-features-raddiagrams-pan-zoom-block_10-vb
    End Class
End Namespace
