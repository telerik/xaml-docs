using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Map;
using static WpfApplication.SamplesCS.Callout.HowToMapIntegration;

namespace WpfApplication.SamplesCS.Callout
{
    public partial class HowToMapIntegration : Window
    {
        public HowToMapIntegration()
        {
            this.InitializeComponent();
        }

        // >> radcallout-how-to-map-integration-example_1_set_up_our_map_object-cs
        public class MapItem : ViewModelBase
        {
            private string caption = string.Empty;
            private Telerik.Windows.Controls.Map.Location location = Location.Empty;

            public MapItem(string caption, Location location)
            {
                Caption = this.caption;
                Location = this.location;
            }

            public string Caption
            {
                get => this.caption;

                set
                {
                    this.caption = value;
                    this.OnPropertyChanged("Caption");
                }
            }

            public Location Location
            {
                get => this.location;

                set
                {
                    this.location = value;
                    this.OnPropertyChanged("Location");
                }
            }
        }
        // << radcallout-how-to-map-integration-example_1_set_up_our_map_object-cs

        // >> radcallout-how-to-map-integration-example_3_create_map_items-cs
        public class ViewModel
        {
            public ObservableCollection<MapItem> Data { get; set; }
            public ViewModel()
            {
                Data = GetMapData();
            }

            private ObservableCollection<MapItem> GetMapData()
            {
                ObservableCollection<MapItem> data = new ObservableCollection<MapItem>
                    {
                        new MapItem("Sofia", new Location(42.6957539183824, 23.3327663758679)),
                        new MapItem("Plovdiv", new Location(42.1429369264591, 24.7498095849434)),
                        new MapItem("Burgas", new Location(42.5131732087098, 27.4611884843576)),
                        new MapItem("Varna", new Location(43.2073941930888, 27.9275176988258))
                    };

                return data;
            }
        }
        // << radcallout-how-to-map-integration-example_3_create_map_items-cs
    }
    class ExampleWindow
    {
        void InitializeComponent()
        {

        }
        object DataContext { get; set; }
        VisualizationLayer visualizationLayer = new VisualizationLayer();

        // >> radcallout-how-to-map-integration-example_4_set_datacontext_of_the_mainwindow-xaml
        public ExampleWindow()
        {
            InitializeComponent();
            this.DataContext = new ViewModel();
        }
        // << radcallout-how-to-map-integration-example_4_set_datacontext_of_the_mainwindow-xaml


        public partial class MainWindow : Window
        {
            VisualizationLayer visualizationLayer;
            void InitializeComponent()
            {

            }

            // >> radcallout-how-to-map-integration-example_5-xaml
            public MainWindow()
            {
                InitializeComponent();
                DataContext = new ViewModel();
                visualizationLayer.SelectionChanged += VisualizationLayer_SelectionChanged;
            }

            private void VisualizationLayer_SelectionChanged(object sender, SelectionChangedEventArgs e)
            {
                VisualizationLayer layer = sender as VisualizationLayer;
                layer.ClearSelection(true);

                if (e.AddedItems != null && e.AddedItems.Count > 0)
                {
                    MapItem item = (MapItem)e.AddedItems[0];
                    UIElement container = layer.GetContainerFromItem(item);
                    if (container != null)
                    {
                        FrameworkElement placementTarget = (FrameworkElement)container;
                        ShowCalloutPopup(placementTarget, item);
                    }
                }
            }

            private void ShowCalloutPopup(FrameworkElement placementTarget, MapItem item)
            {
                CalloutPopupService.CloseAll();

                DataTemplate calloutContentTemplate = TryFindResource("CalloutContentTemplate") as DataTemplate;
                if (calloutContentTemplate != null)
                {
                    var radCallout = new RadCallout()
                    {
                        DataContext = item,
                        ContentTemplate = calloutContentTemplate,
                        ArrowAnchorPoint = new Point(0.18, 1.2),
                        ArrowBasePoint1 = new Point(0.15, 0.5),
                        ArrowBasePoint2 = new Point(0.45, 0.5),
                        TextAlignment = TextAlignment.Left,
                        UseLayoutRounding = true,
                        Width = 280
                    };

                    radCallout.SetBinding(ContentProperty, new Binding());
                    CalloutPopupSettings popupSettings = new CalloutPopupSettings() { AutoClose = false, HorizontalOffset = radCallout.Width / 3, VerticalOffset = -2 };

                    CalloutPopupService.Show(radCallout, placementTarget, popupSettings);
                }
            }
            // << radcallout-how-to-map-integration-example_5-xaml
        }

    }

}