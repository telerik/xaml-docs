Imports System.Windows
Imports Telerik.Windows.Controls.Map
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesProvidersBingRestMapProviderRouting
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        Friend Class WrapperClass

            Private restProvider As BingRestMapProvider

            Private wayPointsLayer As VisualizationLayer = New VisualizationLayer()


            ' >> radmap-features-providers-bing-rest-map-provider-routing-block_2-vb
            Private wayPoints As LocationCollection = New LocationCollection()
            Public Property request As BingRestRouteRequest
            Public Sub SetSource()
                wayPointsLayer.ItemsSource = wayPoints
                request = New BingRestRouteRequest()
                restProvider.CalculateRouteAsync(request)
            End Sub
            Private Sub BingRestMapProvider_CalculateRouteCompleted(sender As Object, e As BingRestRoutingCompletedEventArgs)
            End Sub
            Private Sub BingRestMapProvider_CalculateRouteError(sender As Object, e As BingRestCalculateRouteErrorEventArgs)
                Call MessageBox.Show(e.Error.ToString())
            End Sub
            ' << radmap-features-providers-bing-rest-map-provider-routing-block_2-vb
        End Class
        ' >> radmap-features-providers-bing-rest-map-provider-routing-block_3-vb
        Private wayPoints As LocationCollection = New LocationCollection()
        Public Property request As BingRestRouteRequest
        Public Sub SetMapData()
            Me.wayPointsLayer.ItemsSource = wayPoints
            request = New BingRestRouteRequest()
            wayPoints.Add(New Location(52.5629950395581, 13.359375))
            wayPoints.Add(New Location(48.835797462431, 2.2412109375))
            request.Options.RouteAttributes = BingRestRouteAttributes.RoutePath
            For Each point In wayPoints
                request.Waypoints.Add(point.ToString())
            Next
            Me.restProvider.CalculateRouteAsync(request)
        End Sub
        ' << radmap-features-providers-bing-rest-map-provider-routing-block_3-vb

        ' >> radmap-features-providers-bing-rest-map-provider-routing-block_4-vb
        Private Sub BingRestMapProvider_CalculateRouteCompleted(sender As Object, e As BingRestRoutingCompletedEventArgs)
            Dim route = e.Route
            If route IsNot Nothing Then
                Dim routeLine = CreateNewPolyline(Colors.Blue, 5)

                ' Building the polyline representing the route.
                For Each coordinatePair In route.RoutePath.Line.Coordinates
                    Dim point As Location = New Location(coordinatePair(0), coordinatePair(1))
                    routeLine.Points.Add(point)
                Next
                Me.routeLayer.Items.Add(routeLine)
                ' Bringing the route into view.
                Dim bbox = e.Route.BoundingBox
                Dim rect As LocationRect = New LocationRect(New Location(bbox(2), bbox(1)), New Location(bbox(0), bbox(3)))
                Me.myMap.SetView(rect)
            End If
        End Sub
        Private Function CreateNewPolyline(color As Color, thickness As Double) As PolylineData
            Dim routeLine As PolylineData = New PolylineData() With {
                    .ShapeFill = New MapShapeFill() With {
        .Stroke = New SolidColorBrush(color),
        .StrokeThickness = thickness,
        .StrokeDashArray = If(request.Options.Mode = BingRestTravelMode.Walking, New DoubleCollection() From {
            2,
            1
        }, New DoubleCollection())
    },
    .Points = New LocationCollection()
}
            Return routeLine
        End Function


        ' << radmap-features-providers-bing-rest-map-provider-routing-block_4-vb
        Private Sub BingRestMapProvider_CalculateRouteError(sender As Object, e As BingRestCalculateRouteErrorEventArgs)

        End Sub
    End Class
End Namespace
