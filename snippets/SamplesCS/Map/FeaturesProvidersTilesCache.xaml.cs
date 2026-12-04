using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Map;
using System;
using System.IO;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesProvidersTilesCache : Window
    {
        public FeaturesProvidersTilesCache()
        {
            this.InitializeComponent();
        }
    }
    // >> radmap-features-providers-tiles-cache-block_4-cs
    public class CustomCacheStorage : ICacheStorage
    {
        public Stream Load(string fileName)
        {
            // Load the tile using the 'fileName' as an unique identifier to retrieve the corresponding tile.
            // Since this is a stub, return null to satisfy the method contract.
            return null;
        }

        public void LoadAsync(string fileName, Action<byte[]> callback)
        {
            // Load the tile (a byte array) using the 'fileName' as an unique identifier to retrieve the corresponding tile.
            // Pass it to the callback that will be called to return a tile if it is available.

            // callback(tile);
        }

        public void Save(string fileName, DateTime expirationDate, byte[] tile)
        {
            // Save the tile using:
            // the 'fileName' as an unique identifier, 
            // the 'expirationDate' as the date until when the tile will be cached and
            // the 'tile' as the body of the tile image
        }
    }
    // << radmap-features-providers-tiles-cache-block_4-cs
}