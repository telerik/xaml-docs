using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Map;
using System.Collections.ObjectModel;
using System.Linq;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesProvidersBingRestMapProviderElevation : Window
    {
        public FeaturesProvidersBingRestMapProviderElevation()
        {
            this.InitializeComponent();
        }


        public class TestMainWindow
        {
            RadMap myMap;
            BingRestMapProvider restProvider;
            VisualizationLayer visualizationLayer;
            // >> radmap-features-providers-bing-rest-map-provider-elevation-block_2-cs
            private ObservableCollection<ElevationModel> models = new ObservableCollection<ElevationModel>();
            public TestMainWindow()
            {
                this.myMap.Center = new Location(46.9481529297053, 10.9671020507813);
                this.myMap.ZoomLevel = 13;
                models.Add(new ElevationModel() { ModelLocation = new Location(46.9421687679625, 10.9677565097809) });
                models.Add(new ElevationModel() { ModelLocation = new Location(46.9189765706718, 10.9194660186768) });
                models.Add(new ElevationModel() { ModelLocation = new Location(46.923684692032, 10.921847820282) });
                models.Add(new ElevationModel() { ModelLocation = new Location(46.968539, 11.008300) });
                models.Add(new ElevationModel() { ModelLocation = new Location(46.9774489498581, 10.9834121062829) });

                BingRestElevationRequest request = new BingRestElevationRequest();
                request.HeightsType = BingRestElevationHeightsType.SeaLevel;
                request.ElevationType = BingRestElevationRequestType.List;
                request.Points = models.Select(x => x.ModelLocation).ToList();
                this.restProvider.CalculateElevationAsync(request);
            }

            private void BingRestMapProvider_CalculateElevationCompleted(object sender, Telerik.Windows.Controls.Map.BingRestElevationCompletedEventArgs e)
            {
                for (int i = 0; i < e.Elevations[0].Elevations.Count(); i++)
                {
                    models[i].ElevationHeight = e.Elevations[0].Elevations[i];
                }
                this.visualizationLayer.ItemsSource = this.models;
            }

            private void BingRestMapProvider_CalculateElevationError(object sender, Telerik.Windows.Controls.Map.BingRestCalculateElevationErrorEventArgs e)
            {
                MessageBox.Show(e.Error.ToString());
            }
        }
        public class ElevationModel
        {
            public Location ModelLocation { get; set; }
            public double ElevationHeight { get; set; }
        }

        // << radmap-features-providers-bing-rest-map-provider-elevation-block_2-cs
        private void BingRestMapProvider_CalculateElevationCompleted(object sender, BingRestElevationCompletedEventArgs e)
        {

        }

        private void BingRestMapProvider_CalculateElevationError(object sender, BingRestCalculateElevationErrorEventArgs e)
        {

        }
    }
}