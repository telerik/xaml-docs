Imports System.Windows
Imports Telerik.Windows.Controls.Map
Imports System
Imports System.Windows.Input

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class HowToHowtoSelectMapShapes
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radmap-how-to-howto-select-map-shapes-block_3-vb
        Private initialized As Boolean

        ' selected segment and polyline 
        Private selectedLine As MapLine
        Private selectedPolyline As MapPolyline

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
            SetDefaultStyle(polyline)

            Me.polylineLayer.Items.Add(polyline)
            BuildLines(polyline)
        End Sub
        ' << radmap-how-to-howto-select-map-shapes-block_3-vb

        ' >> radmap-how-to-howto-select-map-shapes-block_4-vb
        Private Sub BuildLines(polyline As MapPolyline)
            For i = 0 To polyline.Points.Count - 1 - 1
                Dim point1 = polyline.Points(i)
                Dim point2 = polyline.Points(i + 1)
                Dim line As MapLine = New MapLine() With {
    .Point1 = point1,
    .Point2 = point2
}

                SetDefaultStyle(line)

                AddHandler line.MouseLeftButtonDown, New MouseButtonEventHandler(AddressOf line_MouseLeftButtonDown)
                line.Tag = polyline

                Me.lineLayer.Items.Add(line)
            Next
        End Sub

        Private Sub line_MouseLeftButtonDown(sender As Object, e As MouseButtonEventArgs)
            Dim line As MapLine = TryCast(sender, MapLine)
            If line IsNot Nothing Then
                If selectedLine IsNot Nothing Then
                    SetDefaultStyle(selectedLine)
                End If

                If selectedPolyline IsNot Nothing Then
                    SetDefaultStyle(selectedPolyline)
                End If

                selectedLine = line
                selectedPolyline = TryCast(line.Tag, MapPolyline)

                SetSelectedStyle(selectedLine)
                SetSelectedStyle(selectedPolyline)
            End If
        End Sub
        ' << radmap-how-to-howto-select-map-shapes-block_4-vb

        ' >> radmap-how-to-howto-select-map-shapes-block_5-vb
        Private Sub SetDefaultStyle(shape As MapShape)
            If TypeOf shape Is MapLine Then
                shape.Style = TryCast(Resources("defaultLineStyle"), Style)
            Else
                shape.Style = TryCast(Resources("defaultPolylineStyle"), Style)
            End If
        End Sub

        Private Sub SetSelectedStyle(shape As MapShape)
            If TypeOf shape Is MapLine Then
                shape.Style = TryCast(Resources("selectedLineStyle"), Style)
            Else
                shape.Style = TryCast(Resources("selectedPolylineStyle"), Style)
            End If
        End Sub
        ' << radmap-how-to-howto-select-map-shapes-block_5-vb

    End Class
End Namespace
