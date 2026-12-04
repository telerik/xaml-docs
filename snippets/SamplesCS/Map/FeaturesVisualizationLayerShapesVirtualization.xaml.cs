using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls.Map;
using System.Collections.Generic;
using System;
using System.Linq;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesVisualizationLayerShapesVirtualization : Window
    {
        public FeaturesVisualizationLayerShapesVirtualization()
        {
            this.InitializeComponent();
        }
        // >> radmap-features-visualization-layer-shapes-virtualization-block_3-cs
        public partial class MainPage : UserControl
        {
            MapShapeDataVirtualizationSource mapShapeDataVirtualizationSource = new MapShapeDataVirtualizationSource();
            RadBusyIndicator busyIndicator = new RadBusyIndicator();
            public MainPage()
            {
                this.Loaded += MainPage_Loaded;
            }

            private void MainPage_Loaded(object sender, RoutedEventArgs e)
            {
                this.mapShapeDataVirtualizationSource.BusyIndicator = this.busyIndicator;
                this.mapShapeDataVirtualizationSource.ReadAsync();
            }
        }

        // << radmap-features-visualization-layer-shapes-virtualization-block_3-cs
    }
    // >> radmap-features-visualization-layer-shapes-virtualization-block_4-cs
    public class ShapeDataVirtualizer : IMapItemsVirtualizationSource
    {
        private List<ExtendedDataProvider> sateData;
        private List<ExtendedDataProvider> countyData;
        private bool firstRequest = true;
        private WeakReference layer = null;

        public ShapeDataVirtualizer()
        {
            this.StartRead();
        }

        /// <summary>
        /// Gets or sets the layer this virtualization source belongs to.
        /// </summary>
        private VisualizationLayer Layer
        {
            get
            {
                if (this.layer != null
                    && this.layer.IsAlive)
                {
                    return this.layer.Target as VisualizationLayer;
                }
                else
                {
                    return null;
                }
            }

            set
            {
                this.layer = value != null ? new WeakReference(value) : null;
            }
        }

        public void MapItemsRequest(object sender, MapItemsRequestEventArgs e)
        {
            if (this.firstRequest)
            {
                this.Layer = e.Layer;
                this.firstRequest = false;
            }

            this.QueryItems(e);
        }

        private void QueryItems(MapItemsRequestEventArgs e)
        {
            List<ExtendedDataProvider> shapes = null;
            if (this.sateData != null && this.countyData != null)
            {
                IEnumerable<ExtendedDataProvider> query;

                if (e.MinZoom < 8)
                {
                    // Sate zoom level 
                    query = from ExtendedDataProvider item in this.sateData
                            where this.ShouldBeAdded(e.Region, item)
                            select item;
                }
                else
                {
                    // County zoom level
                    query = from ExtendedDataProvider item in this.countyData
                            where this.ShouldBeAdded(e.Region, item)
                            select item;
                }

                shapes = query.ToList();
            }

            e.CompleteItemsRequest(shapes);
        }

        private bool ShouldBeAdded(LocationRect rect, ExtendedDataProvider item)
        {
            MapShapeData shape = item as MapShapeData;
            if (shape != null)
            {
                return rect.Intersect(shape.GeoBounds);
            }

            return rect.Contains(item.Location);
        }

        private void StartRead()
        {
            AsyncShapeFileReader stateReader = new AsyncShapeFileReader()
            {
                Source = new Uri("/ShapeVirtualization;component/Resources/usa_states.shp", UriKind.Relative),
                ToolTipFormat = "STATE_NAME"
            };

            stateReader.PreviewReadShapeDataCompleted += this.State_PreviewReadShapeDataCompleted;
            stateReader.ReadAsync();

            AsyncShapeFileReader cuntyReader = new AsyncShapeFileReader()
            {
                Source = new Uri("/ShapeVirtualization;component/Resources/County.shp", UriKind.Relative),
                ToolTipFormat = "{COUNTY} ({STATE})"
            };

            cuntyReader.PreviewReadShapeDataCompleted += this.County_PreviewReadShapeDataCompleted;
            cuntyReader.ReadAsync();
        }

        private void State_PreviewReadShapeDataCompleted(object sender, PreviewReadShapeDataCompletedEventArgs e)
        {
            this.sateData = e.Items;
            this.RefreshVisualizationLayer();
        }

        private void County_PreviewReadShapeDataCompleted(object sender, PreviewReadShapeDataCompletedEventArgs e)
        {
            this.countyData = e.Items;
            this.RefreshVisualizationLayer();
        }

        private void RefreshVisualizationLayer()
        {
            if (this.Layer != null)
            {
                this.Layer.RefreshVirtualSource();
            }
        }
    }

    // << radmap-features-visualization-layer-shapes-virtualization-block_4-cs


}