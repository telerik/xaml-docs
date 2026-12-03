using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Map;
using static WpfApplication.SamplesCS.Map.HowToHowtoWraparoundVirtualizationVisualizationlayer;

namespace WpfApplication.SamplesCS.Map
{
    public partial class HowToHowtoWraparoundVirtualizationVisualizationlayer : Window
    {
        public HowToHowtoWraparoundVirtualizationVisualizationlayer()
        {
            this.InitializeComponent();
        }

        // >> radmap-how-to-howto-wraparound-virtualization-visualizationlayer-block_1-cs
        public class CityLocation : ViewModelBase
        {
            private double lattitude;
            private double longitude;
            private string cityName;
            public CityLocation(double latitude, double longitude, string cityName)
            {
                this.Latitude = latitude;
                this.Longitude = longitude;
                this.CityName = cityName;
            }

            public double Latitude
            {
                get
                {
                    return this.lattitude;
                }
                set
                {
                    Location old = this.Location;
                    this.lattitude = value;
                    this.OnPropertyChanged("Latitude");
                    this.OnPropertyChanged("Location");
                }
            }

            public double Longitude
            {
                get
                {
                    return this.longitude;
                }
                set
                {
                    Location old = this.Location;

                    this.longitude = value;
                    this.OnPropertyChanged("Longitude");
                    this.OnPropertyChanged("Location");
                }
            }

            public Location Location
            {
                get
                {
                    return new Location(this.Latitude, this.Longitude);
                }
            }

            public string CityName
            {
                get
                {
                    return this.cityName;
                }
                set
                {
                    this.cityName = value;
                    this.OnPropertyChanged("CityName");
                }
            }
        }
        // << radmap-how-to-howto-wraparound-virtualization-visualizationlayer-block_1-cs

        // >> radmap-how-to-howto-wraparound-virtualization-visualizationlayer-block_2-cs
        public class VirtualizationSource : IMapItemsVirtualizationSource
        {
            private bool isFirstRequest = true;
            private RadMap map;
            private ExampleViewModel dataContext;

            public VirtualizationSource(ExampleViewModel dataContext)
            {
                this.dataContext = dataContext;
            }

            public void MapItemsRequest(object sender, MapItemsRequestEventArgs eventArgs)
            {
                if (this.isFirstRequest)
                {
                    this.map = eventArgs.Layer.MapControl;
                    this.isFirstRequest = false;
                }

                double minZoom = eventArgs.MinZoom;
                // Coercing (normalizing) the map portion of the request in normal [-180; 180] longitude range.
                Location upperLeft = map.GetCoercedLocation(eventArgs.UpperLeft);
                Location lowerRight = map.GetCoercedLocation(eventArgs.LowerRight);

                if (this.dataContext == null)
                    return;
                List<CityLocation> list = this.dataContext.GetCities(
                      upperLeft.Latitude,
                      upperLeft.Longitude,
                      lowerRight.Latitude,
                      lowerRight.Longitude);
                dataContext.SetCities(list, eventArgs);
            }
        }
        // << radmap-how-to-howto-wraparound-virtualization-visualizationlayer-block_2-cs



        // >> radmap-how-to-howto-wraparound-virtualization-visualizationlayer-block_5-cs
        public void SetSource()
        {
            this.visualizationLayer.VirtualizationSource = new VirtualizationSource(this.LayoutRoot.DataContext as ExampleViewModel);
        }
        // << radmap-how-to-howto-wraparound-virtualization-visualizationlayer-block_5-cs

    }
    // >> radmap-how-to-howto-wraparound-virtualization-visualizationlayer-block_3-cs
    public class ExampleViewModel : ViewModelBase
    {
        private MapProviderBase mapProvider;
        public List<CityLocation> PinLocations { get; set; }
        public ExampleViewModel()
        {
            SetProvider();
            this.ZoomLevel = 3;
            this.Center = new Location(52.5243700, 13.4105300);
            PinLocations = new List<CityLocation>();
            GetLocations();
        }

        private void GetLocations()
        {
            PinLocations.Add(new CityLocation(52.52437, 13.41053, "Berlin"));
            PinLocations.Add(new CityLocation(51.50853, -0.12574, "London"));
            PinLocations.Add(new CityLocation(52.37403, 4.88969, "Amsterdam"));
            PinLocations.Add(new CityLocation(40.41650, -3.70256, "Madrid"));
            PinLocations.Add(new CityLocation(41.38879, 2.15899, "Barcelona"));
            PinLocations.Add(new CityLocation(41.89193, 12.51133, "Rome"));
        }

        private void SetProvider()
        {
            OpenStreetMapProvider provider = new OpenStreetMapProvider();
            provider.Layer = OpenStreetMapLayer.Humanitarian;
            this.mapProvider = provider;
        }

        public MapProviderBase Provider
        {
            get
            {
                return this.mapProvider;
            }
        }

        private int zoomLevel;
        public int ZoomLevel
        {
            get
            {
                return this.zoomLevel;
            }
            set
            {
                if (this.zoomLevel != value)
                {
                    this.zoomLevel = value;
                    this.OnPropertyChanged("ZoomLevel");
                }
            }
        }

        private Location center;
        public Location Center
        {
            get
            {
                return this.center;
            }
            set
            {
                if (this.center != value)
                {
                    this.center = value;
                    this.OnPropertyChanged("Center");
                }
            }
        }
        public List<CityLocation> GetCities(double upperLeftLat, double upperLeftLong, double lowerRightLat, double lowerRightLong)
        {
            List<CityLocation> locations = new List<CityLocation>();

            var latLonCondition = PinLocations.Where(x =>
            x.Latitude < upperLeftLat &&
            x.Latitude > lowerRightLat &&
            x.Longitude > upperLeftLong &&
            x.Longitude < lowerRightLong
            );
            foreach (var item in latLonCondition)
            {
                locations.Add(new CityLocation(item.Latitude, item.Longitude, item.CityName));
            }
            return locations;

        }
        /// <summary>
        /// Callback of the GetCities async call.
        /// The method uses the web service response to building objects on the dynamic layer.
        /// </summary>
        internal void SetCities(List<CityLocation> list, MapItemsRequestEventArgs request)
        {
            if (list.Count == 0)
                return;
            // Shifts the cities to the current portion of the request.
            foreach (CityLocation cityLocation in list)
            {
                // Shifts the city to the current portion of the request.
                cityLocation.Longitude = this.TryGetLongitudeMatchInRange(cityLocation.Longitude, request.UpperLeft.Longitude, request.LowerRight.Longitude);
            }
            request.CompleteItemsRequest(list);
        }

        private double TryGetLongitudeMatchInRange(double longitude, double left, double right)
        {
            if (left <= longitude && longitude <= right)
                return longitude;

            double range = this.mapProvider.SpatialReference.MaxLongitude - this.mapProvider.SpatialReference.MinLongitude;

            while (longitude < left)
            {
                longitude += range;
            }
            while (longitude > right)
            {
                longitude -= range;
            }
            return longitude;
        }
    }
    // << radmap-how-to-howto-wraparound-virtualization-visualizationlayer-block_3-cs
}