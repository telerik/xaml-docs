using Telerik.Windows.Controls;
using System.Windows;
using System.ComponentModel;
using Telerik.Windows.Controls.Map;
using System;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesVisualizationLayerDataBinding : Window
    {
        public FeaturesVisualizationLayerDataBinding()
        {
            this.InitializeComponent();
        }

        // >> radmap-features-visualization-layer-data-binding-block_1-cs
        public class MapItem : INotifyPropertyChanged, INotifyLocationChanged
        {
            private double baseZoomLevel = double.NaN;
            private string caption = string.Empty;
            private Location location = Location.Empty;
            private ZoomRange zoomRange = ZoomRange.Empty;

            public MapItem(
                string caption,
                Location location,
                double baseZoomLevel,
                ZoomRange zoomRange)
            {
                this.Caption = caption;
                this.Location = location;
                this.BaseZoomLevel = baseZoomLevel;
                this.ZoomRange = zoomRange;
            }

            public event EventHandler<LocationChangedEventArgs> LocationChanged;

            public event PropertyChangedEventHandler PropertyChanged;

            public double BaseZoomLevel
            {
                get
                {
                    return this.baseZoomLevel;
                }
                set
                {
                    this.baseZoomLevel = value;
                    this.OnPropertyChanged("BaseZoomLevel");
                }
            }

            public string Caption
            {
                get
                {
                    return this.caption;
                }

                set
                {
                    this.caption = value;
                    this.OnPropertyChanged("Caption");
                }
            }

            public Location Location
            {
                get
                {
                    return this.location;
                }

                set
                {
                    var oldLocation = this.location;
                    this.location = value;
                    this.OnPropertyChanged("Location");
                    this.OnLocationChanged(oldLocation, this.location);
                }
            }

            public ZoomRange ZoomRange
            {
                get
                {
                    return this.zoomRange;
                }

                set
                {
                    this.zoomRange = value;
                    this.OnPropertyChanged("ZoomRange");
                }
            }

            private void OnPropertyChanged(string propertyName)
            {
                if (this.PropertyChanged != null)
                {
                    this.PropertyChanged(
                        this,
                        new PropertyChangedEventArgs(propertyName));
                }
            }

            public void OnLocationChanged(Location oldLocation, Location newLocation)
            {
                if (LocationChanged != null)
                {
                    LocationChanged(this, new LocationChangedEventArgs(oldLocation, newLocation));
                }
            }
        }
        // << radmap-features-visualization-layer-data-binding-block_1-cs


        // >> radmap-features-visualization-layer-data-binding-block_3-cs

        public void SetItemsSource()
        {
            this.visualizationLayer.ItemsSource = this.GetMapData();
        }

        private ObservableCollection<MapItem> GetMapData()
        {
            ObservableCollection<MapItem> data = new ObservableCollection<MapItem>();

            data.Add(
                new MapItem(
                    "Sofia",
                    new Location(42.6957539183824, 23.3327663758679),
                    8,
                    new ZoomRange(5, 12)));

            data.Add(
                new MapItem(
                    "Plovdiv",
                    new Location(42.1429369264591, 24.7498095849434),
                    8,
                    new ZoomRange(5, 12)));

            data.Add(
                new MapItem(
                    "Burgas",
                    new Location(42.5131732087098, 27.4611884843576),
                    8,
                    new ZoomRange(5, 12)));

            data.Add(
                new MapItem(
                    "Varna",
                    new Location(43.2073941930888, 27.9275176988258),
                    8,
                    new ZoomRange(5, 12)));
            return data;
        }

        // << radmap-features-visualization-layer-data-binding-block_3-cs

    }
}