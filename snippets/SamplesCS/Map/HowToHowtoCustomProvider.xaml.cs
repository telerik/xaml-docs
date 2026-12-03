using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Map;
using System;
using System.Net;

namespace WpfApplication.SamplesCS.Map
{
    public partial class HowToHowtoCustomProvider : Window
    {
        RadMap map;
        public HowToHowtoCustomProvider()
        {
            this.InitializeComponent();

            // >> radmap-how-to-howto-custom-provider-block_5-cs
            this.map.Provider = new HttpsOpenStreetProvider();
            // << radmap-how-to-howto-custom-provider-block_5-cs
        }

        // >> radmap-how-to-howto-custom-provider-block_1-cs
        public class MyMapProvider : TiledProvider
        {
            /// <summary>
            /// Initializes a new instance of the MyMapProvider class.
            /// </summary>
            public MyMapProvider()
                    : base()
            {
                MyMapSource source = new MyMapSource();
                this.MapSources.Add(source.UniqueId, source);
            }

            /// <summary>
            /// Returns the SpatialReference for the map provider.
            /// </summary>
            public override ISpatialReference SpatialReference
            {
                get
                {
                    return new MercatorProjection();
                }
            }
        }
        // << radmap-how-to-howto-custom-provider-block_1-cs

        // >> radmap-how-to-howto-custom-provider-block_2-cs
        public class MyMapSource : TiledMapSource
        {
            /// <summary>
            /// Initializes a new instance of the MyMapSource class.
            /// </summary>
            public MyMapSource()
                  : base(1, 20, 256, 256)
            {
            }

            /// <summary>
            /// Initialize provider.
            /// </summary>
            public override void Initialize()
            {
                // Raise provider initialized event.
                this.RaiseInitializeCompleted();
            }

            /// <summary>
            /// Gets the image URI.
            /// </summary>
            /// <param name="tileLevel">Tile level.</param>
            /// <param name="tilePositionX">Tile X.</param>
            /// <param name="tilePositionY">Tile Y.</param>
            /// <returns>URI of image.</returns>
            protected override Uri GetTile(int tileLevel, int tilePositionX, int tilePositionY)
            {
                int zoomLevel = ConvertTileToZoomLevel(tileLevel);
                // Prepare tile url somehow ...
                string url = CustomHelper.GetTileUrl(tileLevel, tilePositionX, tilePositionY);
                return new Uri(url);
            }
        }
        // << radmap-how-to-howto-custom-provider-block_2-cs
        private class CustomHelper
        {
            internal static string GetTileUrl(int tileLevel, int tilePositionX, int tilePositionY)
            {
                throw new NotImplementedException();
            }
        }
        // >> radmap-how-to-howto-custom-provider-block_3-cs
        public class HttpsOpenStreetProvider : TiledProvider
        {
            /// <summary>
            /// Initializes a new instance of the MyMapProvider class.
            /// </summary>
            public HttpsOpenStreetProvider()
                  : base()
            {
                OsmTileMapSource source = new HttpsOpenStreetMapnikSource();
                // required as the OSM service requires a non-stock User-Agent header
                source.WebHeaders.Add(HttpRequestHeader.UserAgent, "Mozilla/5.0 (Windows NT 10.0; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/39.0.2171.71 Safari/537.36 Edge/12.0");
                this.MapSources.Add(source.UniqueId, source);

                this.SetupCommands();
            }

            /// <summary>
            /// Returns the SpatialReference for the map provider.
            /// </summary>
            public override ISpatialReference SpatialReference
            {
                get
                {
                    return new MercatorProjection();
                }
            }

            private void SetupCommands()
            {
                this.CommandBindingCollection.Clear();

                string uriString = "/Telerik.Windows.Controls.DataVisualization;component/themes/road.png";

                this.RegisterSetSourceCommand(
                    typeof(HttpsOpenStreetMapnikSource),
                    LocalizationManager.GetString("MapOsmStandardCommand"),
                    null,
                    new Uri(uriString, UriKind.RelativeOrAbsolute),
                    null,
                    null);
            }
        }
        // << radmap-how-to-howto-custom-provider-block_3-cs

        // >> radmap-how-to-howto-custom-provider-block_4-cs
        public class HttpsOpenStreetMapnikSource : OsmTileMapSource
        {
            public HttpsOpenStreetMapnikSource() : base(@"https://{prefix}.tile.openstreetmap.org/{zoom}/{x}/{y}.png")
            {
            }
        }
        // << radmap-how-to-howto-custom-provider-block_4-cs


    }
}