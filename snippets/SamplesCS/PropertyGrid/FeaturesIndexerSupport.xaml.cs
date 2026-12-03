using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System;
using System.Linq;

namespace WpfApplication.SamplesCS.PropertyGrid
{
    public partial class FeaturesIndexerSupport : Window
    {
        public FeaturesIndexerSupport()
        {
            this.InitializeComponent();
        }

        // >> radpropertygrid-features-indexer-support-block_1-cs
        public class League
        {
            public string Name { get; set; }
            public ObservableCollection<Club> Clubs { get; set; }
            public Dictionary<string, Club> ClubsDictionary { get; set; }
        }
        public class Club
        {
            public string Name { get; set; }
            public DateTime Established { get; set; }
            public int StadiumCapacity { get; set; }
            public ObservableCollection<Player> Players { get; set; }
            public Player this[int index]
            {
                get { return this.Players.First(x => x.Number == index); }
            }
        }
        public class Player
        {
            public string Name { get; set; }
            public int Number { get; set; }
            public string Position { get; set; }
        }
        // << radpropertygrid-features-indexer-support-block_1-cs

    }
}