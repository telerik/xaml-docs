using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;

namespace WpfApplication.SamplesCS.TileList
{
    public partial class HowtoSetGroupsDisplayIndices : Window
    {
        public HowtoSetGroupsDisplayIndices()
        {
            this.InitializeComponent();
        }

        // >> radtilelist-howto-set-groups-display-indices-block_4-cs
        private void OnAutoGeneratingTile(object sender, AutoGeneratingTileEventArgs e)
        {
            var item = e.Tile.DataContext as Employee;
            if (item.Occupation.Contains("Manager"))
            {
                e.Tile.Group.DisplayIndex = 0;
                e.Tile.Group.Header = "Managers";
            }
        }
        // << radtilelist-howto-set-groups-display-indices-block_4-cs

    }
    class Employee
    {
        public List<string> Occupation { get; internal set; }
    }
}