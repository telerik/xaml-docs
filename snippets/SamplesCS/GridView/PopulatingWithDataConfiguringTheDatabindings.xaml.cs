using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class PopulatingWithDataConfiguringTheDatabindings : Window
    {
        public PopulatingWithDataConfiguringTheDatabindings()
        {
            this.InitializeComponent();
        }

        // >> radgridview-populating-with-data-configuring-the-databindings-example_1_the_player_class-cs
        public class Player : ViewModelBase
        {
            private string name;
            private int number;

            public string Name
            {
                get { return this.name; }
                set
                {
                    if (value != this.name)
                    {
                        this.name = value;
                        this.RaisePropertyChanged();
                    }
                }
            }

            public int Number
            {
                get { return this.number; }
                set
                {
                    if (value != this.number)
                    {
                        this.number = value;
                        this.RaisePropertyChanged();
                    }
                }
            }
        }
        // << radgridview-populating-with-data-configuring-the-databindings-example_1_the_player_class-cs

        // >> radgridview-populating-with-data-configuring-the-databindings-example_2_create_an_observablecollection_in_the_viewmodel-cs
        public class MainWindowViewModel : ViewModelBase
        {
            private ObservableCollection<Player> players;

            public ObservableCollection<Player> Players
            {
                get
                {
                    if (this.players == null)
                    {
                        this.players = new ObservableCollection<Player>();
                        this.players.Add(new Player() { Name = "Pepe Reina", Number = 25 });
                        this.players.Add(new Player() { Name = "Jamie Carragher", Number = 23 });
                        this.players.Add(new Player() { Name = "Steven Gerrard", Number = 8 });
                        this.players.Add(new Player() { Name = "Fernando Torres", Number = 9 });
                    }

                    return this.players;
                }
            }
        }
        // << radgridview-populating-with-data-configuring-the-databindings-example_2_create_an_observablecollection_in_the_viewmodel-cs
    }
}