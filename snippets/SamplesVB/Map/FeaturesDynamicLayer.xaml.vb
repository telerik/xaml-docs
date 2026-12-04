Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.Map
Imports System.Collections.Generic
Imports System.Windows.Shapes
Imports System.Windows.Media
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesDynamicLayer
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radmap-features-dynamic-layer-block_2-vb
        Public Class MapDynamicSource
            Implements IMapDynamicSource
            Public Sub ItemsRequest(sender As Object, e As ItemsRequestEventArgs) Implements IMapDynamicSource.ItemsRequest
                Dim items As List(Of Object) = New List(Of Object)()
                Dim minZoom = e.MinZoom
                Dim upperLeft = e.UpperLeft
                Dim lowerRight = e.LowerRight
                Dim centerSpot As HotSpot = New HotSpot()
                centerSpot.X = 0.5
                centerSpot.Y = 0.5
                Dim bulgariaLocation As Location = New Location(42.7669999748468, 25.2819999307394)
                Dim currentRegion As LocationRect = New LocationRect(upperLeft, lowerRight)

                If currentRegion.Contains(bulgariaLocation) Then
                    If minZoom = 3 Then
                        Dim ellipse As Ellipse = New Ellipse()
                        ellipse.Width = 15
                        ellipse.Height = 15
                        ellipse.Fill = New SolidColorBrush(Colors.Red)
                        ellipse.SetValue(MapLayer.LocationProperty, bulgariaLocation)
                        MapLayer.SetHotSpot(ellipse, centerSpot)
                        ToolTipService.SetToolTip(ellipse, "Bulgaria")
                        items.Add(ellipse)
                    ElseIf minZoom = 6 Then
                        Dim sofiaEllipse As Ellipse = New Ellipse()
                        sofiaEllipse.Width = 20
                        sofiaEllipse.Height = 20
                        sofiaEllipse.Stroke = New SolidColorBrush(Colors.Red)
                        sofiaEllipse.Fill = New SolidColorBrush(Colors.Transparent)
                        sofiaEllipse.StrokeThickness = 3
                        sofiaEllipse.SetValue(MapLayer.LocationProperty, New Location(42.6957539183824, 23.3327663758679))
                        MapLayer.SetHotSpot(sofiaEllipse, centerSpot)
                        ToolTipService.SetToolTip(sofiaEllipse, "Sofia")
                        items.Add(sofiaEllipse)
                    End If
                End If
                e.CompleteItemsRequest(items)
            End Sub
        End Class
        ' << radmap-features-dynamic-layer-block_2-vb

        ' >> radmap-features-dynamic-layer-block_3-vb
        Public Sub SetDynamicLayer()
            Me.radMap.Provider = New AzureMapProvider() With {
                .SubscriptionKey = "Your Subscription Key"
            }
            Me.dynamicLayer.DynamicSource = New MapDynamicSource()
        End Sub
        ' << radmap-features-dynamic-layer-block_3-vb

    End Class
End Namespace
