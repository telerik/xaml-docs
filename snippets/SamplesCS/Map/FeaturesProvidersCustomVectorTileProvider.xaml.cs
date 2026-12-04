using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Map;
using System;
using System.IO;
using System.Windows.Input;
using static WpfApplication.SamplesCS.Map.FeaturesProvidersCustomVectorTileProvider;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesProvidersCustomVectorTileProvider : Window
    {
        public FeaturesProvidersCustomVectorTileProvider()
        {
            this.InitializeComponent();
        }

        // >> radmap-features-providers-custom-vector-tile-provider-block_1-cs
        public class ArcGisVectorMapSource : UriVectorTileMapSource
        {
            public ArcGisVectorMapSource(string template)
                  : base(template)
            {
                this.UniqueId = "ArcGis Vector Map source";
            }

            protected override Uri GetTile(int tileLevel, int tilePositionX, int tilePositionY)
            {
                Uri baseUri = base.GetTile(tileLevel, tilePositionX, tilePositionY);

                // here you can add accesstoken to the Uri string if needed by the service, or any other modification
                //string uriWithTonen = baseUri.ToString() + string.Format("?token={0}", yourTokenHere);

                return new Uri(baseUri.ToString());
            }
        }
        // << radmap-features-providers-custom-vector-tile-provider-block_1-cs

        // >> radmap-features-providers-custom-vector-tile-provider-block_2-cs
        public class CustomVectorMapSource : UriVectorTileMapSource, IMapStreamSource
        {
            public CustomVectorMapSource(string template)
                  : base(template)
            {
                this.UniqueId = "Custom Vector Map source";
            }

            public Stream GetStream(int tileLevel, int tilePositionX, int tilePositionY)
            {
                // create Stream with the tile image for the requested level, x and y positions
                // return the stream object
                return new MemoryStream();
            }
        }
        // << radmap-features-providers-custom-vector-tile-provider-block_2-cs
    }
    // >> radmap-features-providers-custom-vector-tile-provider-block_3-cs
    public class ArcGisVectorProvider : VectorTileMapProvider
    {
        private const string template = @"https://basemaps.arcgis.com/arcgis/rest/services/World_Basemap_v2/VectorTileServer/tile/{level}/{y}/{x}";
        private ArcGisVectorProvider miniMapProvider;

        public ArcGisVectorProvider()
        {
            this.PrepareSource();

            // This method call and all related code is required only if you want to add custom commands that are displayed in the UI and change the current layout.
            // If you don't need such customization you can omit this code.
            this.RegisterCommands();
        }

        public new object Clone()
        {
            ArcGisVectorProvider clonedProvider = new ArcGisVectorProvider();
            this.miniMapProvider = clonedProvider;

            this.InheritCurrentSource(clonedProvider);
            this.InheritParameters(clonedProvider);

            return clonedProvider;
        }

        private void PrepareSource()
        {
            ArcGisVectorMapSource source = new ArcGisVectorMapSource(template);
            this.MapSources.Add(source.UniqueId, source);
            if (this.miniMapProvider != null && !this.miniMapProvider.MapSources.ContainsKey(source.UniqueId))
            {
                this.miniMapProvider.MapSources.Add(source.UniqueId, source);
            }

            this.TransferStylesToMapSources();
        }

        private void RegisterCommands()
        {
            this.RegisterSetSourceCommand("topographic");
            this.RegisterSetSourceCommand("worldstreets");
        }

        private void RegisterSetSourceCommand(string text)
        {
            CommandDescription description = new CommandDescription()
            {
                Command = new RoutedUICommand(text, "ChangeStyleCommand", typeof(MapProviderBase)),
                CommandParameter = text,
            };
            this.Commands.Add(description);

            var canExecute = new CanExecuteRoutedEventHandler(this.CanExecuteChangeStyleCommand);
            var executeHandler = new ExecutedRoutedEventHandler(this.ExecuteChangeStyleCommand);

            // This includes the custom options also in the Map View Mode list in the UI.
            this.CommandBindingCollection.Add(new CommandBinding(description.Command, executeHandler, canExecute));
        }

        private void CanExecuteChangeStyleCommand(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
        }

        private void ExecuteChangeStyleCommand(object sender, ExecutedRoutedEventArgs e)
        {
            string styleName = e.Parameter as string;
            string outputDir = AppDomain.CurrentDomain.BaseDirectory;
            string projectDir = System.IO.Path.GetFullPath(System.IO.Path.Combine(outputDir, "..", "..", ".."));

            // The file path here points to local files placed in Styles\ESRI\ location in the project directory. 
            // In your case the location may vary so please update this code according to your needs.
            string styleFilePath = String.Format(projectDir + "Styles\\ESRI\\{0}.json", styleName);
            this.StyleFileSource = new Uri(styleFilePath, UriKind.Relative);
        }
    }
    // << radmap-features-providers-custom-vector-tile-provider-block_3-cs


}