Imports System.Windows
Imports System
Imports Telerik.Windows.Controls.Map
Imports System.Windows.Input

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class HowToHowtoResizeMapShapesWithMouseDragging
        Inherits Window
        Private isDragging As Boolean
        Private initialized As Boolean

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radmap-how-to-howto-resize-map-shapes-with-mouse-dragging-block_2-vb
        Private Sub radMap_InitializeCompleted(sender As Object, e As EventArgs)
            If Not initialized Then
                initialized = True

                BuildPolyline()
            End If
        End Sub

        Private Sub BuildPolyline()
            Dim points As LocationCollection = New LocationCollection()
            points.Add(New Location(40, -100))
            points.Add(New Location(41, -101))
            points.Add(New Location(40, -102))
            points.Add(New Location(43, -103))
            points.Add(New Location(45, -97))

            Dim polyline As MapPolyline = New MapPolyline()
            polyline.Points = points

            Me.polylineLayer.Items.Add(polyline)
        End Sub
        ' << radmap-how-to-howto-resize-map-shapes-with-mouse-dragging-block_2-vb

        ' >> radmap-how-to-howto-resize-map-shapes-with-mouse-dragging-block_3-vb
        Private Sub pinPoint_MouseMove(sender As Object, e As MouseEventArgs)
            If Not isDragging Then Return

            Dim pinPoint = TryCast(sender, MapPinPoint)
            Dim oldLocation = MapLayer.GetLocation(pinPoint)
            Dim location = Telerik.Windows.Controls.Map.Location.GetCoordinates(Me.radMap, e.GetPosition(Me.radMap))
            Call MapLayer.SetLocation(TryCast(sender, DependencyObject), location)

            Dim polyline = TryCast(Me.polylineLayer.Items(0), MapPolyline)
            For i = 0 To polyline.Points.Count - 1
                Dim locationPoint = polyline.Points(i)
                If locationPoint = oldLocation Then
                    polyline.Points(i) = location
                    Exit For
                End If
            Next
            e.Handled = True

        End Sub
        ' << radmap-how-to-howto-resize-map-shapes-with-mouse-dragging-block_3-vb

    End Class
End Namespace
