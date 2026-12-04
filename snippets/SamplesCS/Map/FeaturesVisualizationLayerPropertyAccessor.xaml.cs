using Telerik.Windows.Controls;
using System.Windows;
using System.ComponentModel;
using Telerik.Windows.Controls.Map;
using System;
using System.Collections;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesVisualizationLayerPropertyAccessor : Window
    {
        public FeaturesVisualizationLayerPropertyAccessor()
        {
            this.InitializeComponent();
        }

        // >> radmap-features-visualization-layer-property-accessor-block_1-cs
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
                    this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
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
        // << radmap-features-visualization-layer-property-accessor-block_1-cs

        // >> radmap-features-visualization-layer-property-accessor-block_2-cs
        public class CustomPropertyAccessor : IMapPropertyAccessor
        {
            public double GetDouble(object item, DataMember dataMember)
            {
                double value = double.NaN;

                MapItem mapItem = item as MapItem;
                if (mapItem != null)
                {
                    switch (dataMember)
                    {
                        case DataMember.MaxScale:
                            break;

                        case DataMember.MinScale:
                            break;

                        case DataMember.ZoomLevel:
                            // Base zoom level
                            value = mapItem.BaseZoomLevel;
                            break;
                    }
                }

                return value;
            }

            public HotSpot GetHotspot(object item)
            {
                return null;
            }

            public Location GetLocation(object item)
            {
                Location location = Location.Empty;

                MapItem mapItem = item as MapItem;
                if (mapItem != null)
                {
                    location = mapItem.Location;
                }

                return location;
            }

            public int GetZIndex(object item)
            {
                int value = int.MinValue;
                return value;
            }

            public ZoomRange GetZoomRange(object item)
            {
                ZoomRange zoomRange = ZoomRange.Empty;

                MapItem mapItem = item as MapItem;
                if (mapItem != null)
                {
                    zoomRange = mapItem.ZoomRange;
                }

                return zoomRange;
            }
        }
        // << radmap-features-visualization-layer-property-accessor-block_2-cs
        VisualizationLayer visualizationLayer = new VisualizationLayer();
        // >> radmap-features-visualization-layer-property-accessor-block_3-cs
        public void VisualizationLayerSettings()
        {
            this.visualizationLayer.PropertyAccessor = new CustomPropertyAccessor();
            this.visualizationLayer.UseDefaultPropertyAccessor = false;
            this.visualizationLayer.ItemsSource = this.GetMapData();
        }
        // << radmap-features-visualization-layer-property-accessor-block_3-cs


        private IEnumerable GetMapData()
        {
            throw new NotImplementedException();
        }


    }
}