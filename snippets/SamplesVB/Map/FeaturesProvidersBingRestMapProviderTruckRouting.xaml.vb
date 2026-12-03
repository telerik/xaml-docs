Imports System.Windows
Imports Telerik.Windows.Controls.Map
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesProvidersBingRestMapProviderTruckRouting
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radmap-features-providers-bing-rest-map-provider-truck-routing-block_2-vb
        Private Sub RequestTruckRoute()
            Dim request As BingRestTruckRouteRequest = New BingRestTruckRouteRequest()
            request.RoutePoints.Add(New BingRestTruckWaypoint("590 Crane Ave, Pittsburgh, PA"))
            request.RoutePoints.Add(New BingRestTruckWaypoint("600 Forbes Ave, Pittsburgh, PA"))
            request.Options.RouteAttributes = BingRestTruckRouteAttribute.RoutePath
            request.Options.VehicleSpec = New BingRestVehicleSpec() With {
                .VehicleHazardousMaterials = HazardousMaterial.Flammable
            }

            Me.bingRestMapProvider.CalculateTruckRouteAsync(request)
        End Sub
        ' << radmap-features-providers-bing-rest-map-provider-truck-routing-block_2-vb

        ' >> radmap-features-providers-bing-rest-map-provider-truck-routing-block_3-vb
        Private Sub BingRestMapProvider_CalculateTruckRouteCompleted(sender As Object, e As BingRestRoutingCompletedEventArgs)
            Dim route = e.Route
            If route IsNot Nothing Then
                Dim routeLine As PolylineData = New PolylineData() With {
    .ShapeFill = New MapShapeFill() With {
        .Stroke = Brushes.Green,
        .StrokeThickness = 5
    },
    .Points = New LocationCollection()
}

                For Each coordinatePair In route.RoutePath.Line.Coordinates
                    Dim point As Location = New Location(coordinatePair(0), coordinatePair(1))
                    routeLine.Points.Add(point)
                Next

                Me.routeLayer.Items.Add(routeLine)

                Dim bbox = e.Route.BoundingBox
                Dim rect As LocationRect = New LocationRect(New Location(bbox(2), bbox(1)), New Location(bbox(0), bbox(3)))
                Me.radMap.SetView(rect)
            End If
        End Sub
        ' << radmap-features-providers-bing-rest-map-provider-truck-routing-block_3-vb

        ' >> radmap-features-providers-bing-rest-map-provider-truck-routing-block_4-vb
        Private Sub BingRestMapProvider_CalculateTruckRouteError(sender As Object, e As BingRestCalculateRouteErrorEventArgs)
            Dim [error] = e.Error
        End Sub
        ' << radmap-features-providers-bing-rest-map-provider-truck-routing-block_4-vb

        Friend Class WrapperClass
            ' >> radmap-features-providers-bing-rest-map-provider-truck-routing-block_5-vb
            Private Sub RequestTruckRoute()
                Dim request As BingRestTruckRouteRequest = New BingRestTruckRouteRequest()

                request.DistanceUnit = DistanceUnit.Kilometer
                request.Options.RouteAttributes = BingRestTruckRouteAttribute.RoutePath
                request.Options.Heading = 270
                request.Options.Avoid = BingRestTruckRouteAvoidance.Tolls
                request.Options.VehicleSpec = New BingRestVehicleSpec() With {
                    .VehicleHazardousMaterials = HazardousMaterial.Flammable
                }

                ' add RoutePoints and request the route here
            End Sub
            ' << radmap-features-providers-bing-rest-map-provider-truck-routing-block_5-vb
        End Class

    End Class
End Namespace
