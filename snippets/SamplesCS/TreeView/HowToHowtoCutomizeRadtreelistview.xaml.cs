using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class HowToHowtoCutomizeRadtreelistview : Window
    {
        public HowToHowtoCutomizeRadtreelistview()
        {
            this.InitializeComponent();
        }

        // >> radtreeview-how-to-howto-cutomize-radtreelistview-block_2-cs
        public class League
        {
            public string Name { get; set; }
            public League()
            {
                Items = new ObservableCollection<Team>();
            }
            public ObservableCollection<Team> Items { get; set; }
        }

        public class Team
        {
            public string Name { get; set; }
            public Team()
            {
                Items = new ObservableCollection<Player>();
            }
            public ObservableCollection<Player> Items { get; set; }
        }

        public class Player
        {
            public string Name { get; set; }
        }
        // << radtreeview-how-to-howto-cutomize-radtreelistview-block_2-cs

        // >> radtreeview-how-to-howto-cutomize-radtreelistview-block_3-cs
        public partial class MainWindow : Window
        {
            public ObservableCollection<League> Data { get; set; }
            public void SetDataContext()
            {
                Data = GetData();
                this.DataContext = this;
            }

            private ObservableCollection<League> GetData()
            {
                var result = new ObservableCollection<League>();
                for (int i = 0; i < 2; i++)
                {
                    League league = new League() { Name = "League " + i };
                    for (int j = 0; j < 4; j++)
                    {
                        Team team = new Team() { Name = "Team " + j };
                        league.Items.Add(team);
                        for (int p = 0; p < 10; p++)
                        {
                            Player player = new Player() { Name = "Player " + p };
                            team.Items.Add(player);
                        }
                    }
                    result.Add(league);
                }
                return result;
            }
        }
        // << radtreeview-how-to-howto-cutomize-radtreelistview-block_3-cs

    }
}