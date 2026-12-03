using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Map;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesProvidersBingRestMapProviderRouting : Window
    {
        public FeaturesProvidersBingRestMapProviderRouting()
        {
            this.InitializeComponent();
        }
        class WrapperClass
        {

            BingRestMapProvider restProvider;

            private VisualizationLayer wayPointsLayer = new VisualizationLayer();


            // >> radmap-features-providers-bing-rest-map-provider-routing-block_2-cs
            private LocationCollection wayPoints = new LocationCollection();
            public BingRestRouteRequest request { get; set; }
            public void SetSource()
            {
                this.wayPointsLayer.ItemsSource = this.wayPoints;
                request = new BingRestRouteRequest();
                this.restProvider.CalculateRouteAsync(request);
            }
            private void BingRestMapProvider_CalculateRouteCompleted(object sender, BingRestRoutingCompletedEventArgs e)
            {
            }
            private void BingRestMapProvider_CalculateRouteError(object sender, BingRestCalculateRouteErrorEventArgs e)
            {
                MessageBox.Show(e.Error.ToString());
            }
            // << radmap-features-providers-bing-rest-map-provider-routing-block_2-cs
        }
        // >> radmap-features-providers-bing-rest-map-provider-routing-block_3-cs
        private LocationCollection wayPoints = new LocationCollection();
        public BingRestRouteRequest request { get; set; }
        public void SetMapData()
        {
            this.wayPointsLayer.ItemsSource = this.wayPoints;
            request = new BingRestRouteRequest();
            wayPoints.Add(new Location(52.5629950395581, 13.359375));
            wayPoints.Add(new Location(48.835797462431, 2.2412109375));
            request.Options.RouteAttributes = BingRestRouteAttributes.RoutePath;
            foreach (var point in wayPoints)
            {
                request.Waypoints.Add(point.ToString());
            }
            this.restProvider.CalculateRouteAsync(request);
        }
        // << radmap-features-providers-bing-rest-map-provider-routing-block_3-cs

        // >> radmap-features-providers-bing-rest-map-provider-routing-block_4-cs
        private void BingRestMapProvider_CalculateRouteCompleted(object sender, BingRestRoutingCompletedEventArgs e)
        {
            Telerik.Windows.Controls.DataVisualization.Map.BingRest.Route route = e.Route;
            if (route != null)
            {
                PolylineData routeLine = this.CreateNewPolyline(Colors.Blue, 5);

                // Building the polyline representing the route.
                foreach (double[] coordinatePair in route.RoutePath.Line.Coordinates)
                {
                    Location point = new Location(coordinatePair[0], coordinatePair[1]);
                    routeLine.Points.Add(point);
                }
                this.routeLayer.Items.Add(routeLine);
                // Bringing the route into view.
                double[] bbox = e.Route.BoundingBox;
                LocationRect rect = new LocationRect(new Location(bbox[2], bbox[1]), new Location(bbox[0], bbox[3]));
                this.myMap.SetView(rect);
            }
        }
        private PolylineData CreateNewPolyline(Color color, double thickness)
        {
            PolylineData routeLine = new PolylineData()
            {
                ShapeFill = new MapShapeFill()
                {
                    Stroke = new SolidColorBrush(color),
                    StrokeThickness = thickness,
                    StrokeDashArray = this.request.Options.Mode == BingRestTravelMode.Walking ? new DoubleCollection() { 2, 1 } : new DoubleCollection(),
                },
                Points = new LocationCollection(),
            };
            return routeLine;
        }


        // << radmap-features-providers-bing-rest-map-provider-routing-block_4-cs
        private void BingRestMapProvider_CalculateRouteError(object sender, BingRestCalculateRouteErrorEventArgs e)
        {

        }
    }
}