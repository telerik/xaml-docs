using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class GettingStartedBuildingHierarchicalGridView : Window
    {
        public GettingStartedBuildingHierarchicalGridView()
        {
            this.InitializeComponent();
            // >> radgridview-getting-started-building-hierarchical-grid-view-setting_the_control_s_itemssource-cs
            this.HierarchicalGridView.ItemsSource = DivisionsService.GetDivisions();
            // << radgridview-getting-started-building-hierarchical-grid-view-setting_the_control_s_itemssource-cs

        }

        // >> radgridview-getting-started-building-hierarchical-grid-view-the_team_class-cs
        public class Team
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int Place { get; set; }
        }
        // << radgridview-getting-started-building-hierarchical-grid-view-the_team_class-cs

        // >> radgridview-getting-started-building-hierarchical-grid-view-the_division_class-cs
        public class Division
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public List<Team> Teams { get; set; }
        }
        // << radgridview-getting-started-building-hierarchical-grid-view-the_division_class-cs

        // >> radgridview-getting-started-building-hierarchical-grid-view-the_divisionsservice_class-cs
        public class DivisionsService
        {
            public static ObservableCollection<Division> GetDivisions()
            {
                return new ObservableCollection<Division>
                {
                    new Division
                    {
                        Id = 1,
                        Name = "Division A",
                        Teams = new List<Team>
                        {
                            new Team { Id = 1, Name = "Team I", Place = 1 },
                            new Team { Id = 2, Name = "Team II", Place = 2 },
                            new Team { Id = 3, Name = "Team III", Place = 3 }
                        }
                    },
                    new Division
                    {
                        Id = 2,
                        Name = "Division B",
                        Teams = new List<Team>
                        {
                            new Team { Id = 1, Name = "Team Red", Place = 1 },
                            new Team { Id = 2, Name = "Team Green", Place = 2 },
                            new Team { Id = 3, Name = "Team Blue", Place = 3 }
                        }
                    },
                    new Division
                    {
                        Id = 3,
                        Name = "Division C",
                        Teams = new List<Team>
                        {
                            new Team { Id = 1, Name = "Team Alpha", Place = 1 },
                            new Team { Id = 2, Name = "Team Beta", Place = 2 },
                            new Team { Id = 3, Name = "Team Gama", Place = 3 }
                        }
                    }
                };
            }
        }
        // << radgridview-getting-started-building-hierarchical-grid-view-the_divisionsservice_class-cs      
    }
}