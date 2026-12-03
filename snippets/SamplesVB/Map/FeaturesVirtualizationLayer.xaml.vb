Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.Map
Imports System.Windows.Shapes
Imports System.Windows.Media
Imports System.Windows.Controls
Imports System.Collections.Generic

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesVirtualizationLayer
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radmap-features-virtualization-layer-block_2-vb
        Public Class MapVirtualizationSource
            Implements IMapVirtualizationSource
            Private Shared ReadOnly bulgariaLocation As Location = New Location(42.7669999748468, 25.2819999307394)
            Private Shared ReadOnly sofiaLocation As Location = New Location(42.6957539183824, 23.3327663758679)

            Private Property BulgariaEllipse As Ellipse
            Private Property SofiaEllipse As Ellipse

            Public Sub New()
                'Exectued ot UI thread
                BulgariaEllipse = New Ellipse()
                BulgariaEllipse.Width = 15
                BulgariaEllipse.Height = 15
                BulgariaEllipse.Fill = New SolidColorBrush(Colors.Red)
                BulgariaEllipse.SetValue(MapLayer.LocationProperty, bulgariaLocation)
                Call MapLayer.SetHotSpot(BulgariaEllipse, New HotSpot With {
                    .X = 0.5,
                    .Y = 0.5
                })
                ToolTipService.SetToolTip(BulgariaEllipse, "Bulgaria")

                SofiaEllipse = New Ellipse()
                SofiaEllipse.Width = 20
                SofiaEllipse.Height = 20
                SofiaEllipse.Stroke = New SolidColorBrush(Colors.Red)
                SofiaEllipse.Fill = New SolidColorBrush(Colors.Transparent)
                SofiaEllipse.StrokeThickness = 3
                SofiaEllipse.SetValue(MapLayer.LocationProperty, sofiaLocation)
                Call MapLayer.SetHotSpot(SofiaEllipse, New HotSpot With {
                    .X = 0.5,
                    .Y = 0.5
                })
                ToolTipService.SetToolTip(SofiaEllipse, "Sofia")
            End Sub

            Public Sub BackgroundItemsRequest(sender As Object, e As BackgroundItemsRequestEventArgs) Implements IMapVirtualizationSource.BackgroundItemsRequest
                Dim currentRegion As LocationRect = New LocationRect(e.UpperLeft, e.LowerRight)

                Dim visibleItems As List(Of Object) = New List(Of Object)()

                If currentRegion.Contains(bulgariaLocation) Then
                    If e.MinZoom = 3 Then
                        visibleItems.Add(BulgariaEllipse)
                    ElseIf e.MinZoom = 6 Then
                        visibleItems.Add(SofiaEllipse)
                    End If
                End If
                e.CompleteItemsRequest(visibleItems)
            End Sub
        End Class
        ' << radmap-features-virtualization-layer-block_2-vb

        ' >> radmap-features-virtualization-layer-block_3-vb
        Public Sub SetLayer()
            Me.radMap.Provider = New OpenStreetMapProvider()
            Me.virtualizationLayer.VirtualizationSource = New MapVirtualizationSource()
        End Sub
        ' << radmap-features-virtualization-layer-block_3-vb

    End Class
End Namespace
