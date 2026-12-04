using Telerik.Windows.Controls;
using System.Windows;
using System.ComponentModel;
using System.Windows.Media;
using Telerik.Windows.Controls.Map;
using System;
using System.Windows.Controls;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Linq;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesVisualizationLayerItemsSelection : Window
    {
        public FeaturesVisualizationLayerItemsSelection()
        {
            this.InitializeComponent();
        }

        // >> radmap-features-visualization-layer-items-selection-block_2-cs
        public class MapItem : INotifyPropertyChanged
        {
            private static SolidColorBrush RegularBrush = new SolidColorBrush(Colors.Green);
            private static SolidColorBrush SelectedBrush = new SolidColorBrush(Colors.Red);

            private string caption = string.Empty;
            private Location location = Location.Empty;
            private bool isSelected = false;
            private SolidColorBrush background = RegularBrush;

            public MapItem(
                string caption,
                Location location)
            {
                this.Caption = caption;
                this.Location = location;
            }

            public event PropertyChangedEventHandler PropertyChanged;

            public SolidColorBrush Background
            {
                get
                {
                    return this.background;
                }

                set
                {
                    this.background = value;
                    this.OnPropertyChanged("Background");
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

            public bool IsSelected
            {
                get
                {
                    return this.isSelected;
                }

                set
                {
                    this.isSelected = value;
                    this.Background = this.isSelected ? SelectedBrush : RegularBrush;
                    this.OnPropertyChanged("IsSelected");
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
                    this.location = value;
                    this.OnPropertyChanged("Location");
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
        }
        // << radmap-features-visualization-layer-items-selection-block_2-cs

        // >> radmap-features-visualization-layer-items-selection-block_4-cs

        private Random rnd = new Random();

        public void SelectLocations()
        {
            LocationRect usa = new LocationRect(
                new Location(50, -120),
                new Location(30, -70));
            this.visualizationLayer.ItemsSource = this.GeneratePoiCollection(50, usa);
        }

        private void GenerateMapItem(
            ObservableCollection<MapItem> data,
            Location location,
            int index)
        {
            MapItem poi = new MapItem(
                string.Format("Item {0}", index),
                location);

            data.Add(poi);
        }

        private ObservableCollection<MapItem> GeneratePoiCollection(int count, LocationRect region)
        {
            ObservableCollection<MapItem> data = new ObservableCollection<MapItem>();

            for (int i = 0; i < count; i++)
            {
                Location baseLocation = new Location(
                        region.North - rnd.NextDouble() * region.GeoSize.Height,
                        region.West + rnd.NextDouble() * region.GeoSize.Width);
                this.GenerateMapItem(data, baseLocation, i);
            }

            return data;
        }

        private void LayerSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.RemovedItems != null)
            {
                foreach (MapItem item in e.RemovedItems)
                {
                    item.IsSelected = false;
                }
            }

            if (e.AddedItems != null)
            {
                foreach (MapItem item in e.AddedItems)
                {
                    item.IsSelected = true;
                }
            }
        }

        // << radmap-features-visualization-layer-items-selection-block_4-cs

        // >> radmap-features-visualization-layer-items-selection-block_7-cs
        private void ShowSelectedItems(object sender, RoutedEventArgs e)
        {
            string condition = this.filter.Text.Trim();
            double minSqkm;
            if (double.TryParse(condition, out minSqkm))
            {
                IEnumerable<object> itemsToSelect = from MapShapeData item in this.visualizationLayer.Items
                                                    where ((double)item.ExtendedData.GetValue("SQKM")) > minSqkm * 1000d
                                                    select item;
                this.visualizationLayer.Select(itemsToSelect, true);
            }
        }

        private void ReverseSelection(object sender, RoutedEventArgs e)
        {
            this.visualizationLayer.ReverseSelection(this.visualizationLayer.Items);
        }
        // << radmap-features-visualization-layer-items-selection-block_7-cs

    }
}