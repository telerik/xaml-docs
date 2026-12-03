using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Map;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesProvidersBingRestMapProviderSearchLocation : Window

    {
        BingRestMapProvider provider;
        public FeaturesProvidersBingRestMapProviderSearchLocation()
        {
            this.InitializeComponent();
            // >> radmap-features-providers-bing-rest-map-provider-search-location-block_5-cs
            BingRestMapProvider provider = new BingRestMapProvider(MapMode.Aerial, true, "Your Bing Map Key");
            BingRestSearchLocationRequest request = new BingRestSearchLocationRequest();
            request.SearchLocationOptions.UseUnstructuredQuery = true;
            request.Query = "Your query";
            this.provider.SearchLocationAsync(request);
            // << radmap-features-providers-bing-rest-map-provider-search-location-block_5-cs
        }

        // >> radmap-features-providers-bing-rest-map-provider-search-location-block_2-cs

        private void bingMap_MapMouseClick(object sender, MapMouseRoutedEventArgs eventArgs)
        {
            GetSearchData(eventArgs.Location);
        }
        private void GetSearchData(Location location)
        {
            // Build location request.
            BingRestSearchLocationRequest request = new BingRestSearchLocationRequest();
            request.Query = location.ToString();
            // Call the location service.            
            this.restProvider.SearchLocationAsync(request);
        }
        private void restProvider_SearchLocationCompleted(object sender, BingRestSearchLocationCompletedEventArgs e)
        {
            foreach (Telerik.Windows.Controls.DataVisualization.Map.BingRest.Location location in e.Locations)
            {
                MessageBox.Show(string.Format("Address: {0}", location.Address.FormattedAddress));
            }
        }
        private void restProvider_SearchLocationError(object sender, BingRestSearchLocationErrorEventArgs e)
        {
            MessageBox.Show(e.Error.ToString());
        }
        // << radmap-features-providers-bing-rest-map-provider-search-location-block_2-cs

        public partial class MainWindow : Window
        {
            RadMap myMap;
            BingRestMapProvider restProvider;

            // >> radmap-features-providers-bing-rest-map-provider-search-location-block_4-cs

            public MainWindow()
            {
                this.myMap.Loaded += Map_Loaded;
            }

            private void Map_Loaded(object sender, RoutedEventArgs e)
            {
                // Build location request.
                BingRestSearchLocationRequest data = new BingRestSearchLocationRequest();
                data.Query = "162 South Avenue, Bloomington, MN 55425";
                // Call the location service.    
                this.restProvider.SearchLocationAsync(data);
            }

            private void restProvider_SearchLocationCompleted(object sender, BingRestSearchLocationCompletedEventArgs e)
            {
                double[] bbox = e.Locations[0].BoundingBox;
                LocationRect rect = new LocationRect(new Location(bbox[2], bbox[1]), new Location(bbox[0], bbox[3]));
                this.myMap.SetView(rect);
                foreach (Telerik.Windows.Controls.DataVisualization.Map.BingRest.Location location in e.Locations)
                {
                    var coordinates = location.GeocodePoints[0].Coordinates;
                    double latitude = coordinates[0];
                    double longitude = coordinates[1];
                    MessageBox.Show(string.Format("Longitude: {0}, Latitude: {1}, Address: {2}", longitude, latitude, location.Address.FormattedAddress));
                }
            }

            private void restProvider_SearchLocationError(object sender, BingRestSearchLocationErrorEventArgs e)
            {
                MessageBox.Show(e.Error.ToString());
            }
            // << radmap-features-providers-bing-rest-map-provider-search-location-block_4-cs
        }




    }
}