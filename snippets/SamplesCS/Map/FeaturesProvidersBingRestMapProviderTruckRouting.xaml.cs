using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Map;
using System.Windows.Media;
using System;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesProvidersBingRestMapProviderTruckRouting : Window
    {
        public FeaturesProvidersBingRestMapProviderTruckRouting()
        {
            this.InitializeComponent();
        }

        // >> radmap-features-providers-bing-rest-map-provider-truck-routing-block_2-cs
        private void RequestTruckRoute()
        {
            BingRestTruckRouteRequest request = new BingRestTruckRouteRequest();
            request.RoutePoints.Add(new BingRestTruckWaypoint("590 Crane Ave, Pittsburgh, PA"));
            request.RoutePoints.Add(new BingRestTruckWaypoint("600 Forbes Ave, Pittsburgh, PA"));
            request.Options.RouteAttributes = BingRestTruckRouteAttribute.RoutePath;
            request.Options.VehicleSpec = new BingRestVehicleSpec() { VehicleHazardousMaterials = HazardousMaterial.Flammable };

            this.bingRestMapProvider.CalculateTruckRouteAsync(request);
        }
        // << radmap-features-providers-bing-rest-map-provider-truck-routing-block_2-cs

        // >> radmap-features-providers-bing-rest-map-provider-truck-routing-block_3-cs
        private void BingRestMapProvider_CalculateTruckRouteCompleted(object sender, BingRestRoutingCompletedEventArgs e)
        {
            Telerik.Windows.Controls.DataVisualization.Map.BingRest.Route route = e.Route;
            if (route != null)
            {
                PolylineData routeLine = new PolylineData()
                {
                    ShapeFill = new MapShapeFill() { Stroke = Brushes.Green, StrokeThickness = 5, },
                    Points = new LocationCollection(),
                };

                foreach (double[] coordinatePair in route.RoutePath.Line.Coordinates)
                {
                    Location point = new Location(coordinatePair[0], coordinatePair[1]);
                    routeLine.Points.Add(point);
                }

                this.routeLayer.Items.Add(routeLine);

                double[] bbox = e.Route.BoundingBox;
                LocationRect rect = new LocationRect(new Location(bbox[2], bbox[1]), new Location(bbox[0], bbox[3]));
                this.radMap.SetView(rect);
            }
        }
        // << radmap-features-providers-bing-rest-map-provider-truck-routing-block_3-cs

        // >> radmap-features-providers-bing-rest-map-provider-truck-routing-block_4-cs
        private void BingRestMapProvider_CalculateTruckRouteError(object sender, Telerik.Windows.Controls.Map.BingRestCalculateRouteErrorEventArgs e)
        {
            Exception error = e.Error;
        }
        // << radmap-features-providers-bing-rest-map-provider-truck-routing-block_4-cs

        class WrapperClass
        {
            // >> radmap-features-providers-bing-rest-map-provider-truck-routing-block_5-cs
            private void RequestTruckRoute()
            {
                BingRestTruckRouteRequest request = new BingRestTruckRouteRequest();

                request.DistanceUnit = DistanceUnit.Kilometer;
                request.Options.RouteAttributes = BingRestTruckRouteAttribute.RoutePath;
                request.Options.Heading = 270;
                request.Options.Avoid = BingRestTruckRouteAvoidance.Tolls;
                request.Options.VehicleSpec = new BingRestVehicleSpec() { VehicleHazardousMaterials = HazardousMaterial.Flammable };

                // add RoutePoints and request the route here
            }
            // << radmap-features-providers-bing-rest-map-provider-truck-routing-block_5-cs
        }

    }
}