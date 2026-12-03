using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class HowToAddContextMenu : Window
    {
        public HowToAddContextMenu()
        {
            this.InitializeComponent();
        }

        // >> radtreeview-how-to-add-context-menu-block_1-cs
        public enum ActionToTake
        {
            CreateSibling,
            Delete
        }

        public class UpdateNeededEventArgs : EventArgs
        {
            public ActionToTake ActionToTake { get; set; }
        }

        public abstract class BaseModel : ViewModelBase
        {
            public BaseModel()
            {
                this.DeleteCommand = new DelegateCommand(OnDeleteCommandExecuted);
                this.NewSiblingCommand = new DelegateCommand(OnNewSiblingCommandExecuted);
                this.NewChildCommand = new DelegateCommand(OnNewChildExecuted);
            }

            public ICommand DeleteCommand { get; private set; }
            public ICommand NewSiblingCommand { get; private set; }

            public ICommand NewChildCommand { get; private set; }

            public event EventHandler<UpdateNeededEventArgs> UpdateNeeded;

            protected abstract void OnNewChildExecuted(object obj);

            protected virtual void OnUpdateNeeded(UpdateNeededEventArgs e)
            {
                EventHandler<UpdateNeededEventArgs> handler = UpdateNeeded;
                handler?.Invoke(this, e);
            }

            private void OnDeleteCommandExecuted(object obj)
            {
                this.OnUpdateNeeded(new UpdateNeededEventArgs() { ActionToTake = ActionToTake.Delete });
            }

            private void OnNewSiblingCommandExecuted(object obj)
            {
                this.OnUpdateNeeded(new UpdateNeededEventArgs() { ActionToTake = ActionToTake.CreateSibling });
            }
        }

        public class Division : BaseModel
        {
            public Division(string name)
            {
                this.Name = name;
            }
            private string name;
            public string Name
            {
                get
                {
                    return this.name;
                }
                set
                {
                    if (this.name != value)
                    {
                        this.name = value;
                        this.OnPropertyChanged("Name");
                    }
                }
            }

            protected override void OnNewChildExecuted(object obj)
            {
                // Add children here
            }
        }

        public class League : BaseModel
        {
            private ObservableCollection<Division> divisions = new ObservableCollection<Division>();

            public League(string name, ObservableCollection<Division> divisions)
            {
                this.Name = name;
                this.Divisions = divisions;

                foreach (Division division in this.Divisions)
                {
                    division.UpdateNeeded += Division_UpdateNeeded;
                }
            }

            public string Name
            {
                get;
                set;
            }
            public ObservableCollection<Division> Divisions
            {
                get
                {
                    return this.divisions;
                }

                set
                {
                    if (this.divisions != value)
                    {
                        this.divisions = value;
                        this.OnPropertyChanged("Divisions");
                    }
                }
            }

            protected override void OnNewChildExecuted(object obj)
            {
                this.Divisions.Add(new Division("New Division"));
            }

            private void Division_UpdateNeeded(object sender, UpdateNeededEventArgs e)
            {
                switch (e.ActionToTake)
                {
                    case ActionToTake.CreateSibling:
                        this.Divisions.Add(new Division("New Division"));
                        break;
                    case ActionToTake.Delete:
                        var divisionToDelete = sender as Division;
                        this.Divisions.Remove(divisionToDelete);
                        break;
                    default:
                        break;
                }
            }
        }

        public class ViewModel : ViewModelBase
        {
            private ObservableCollection<League> leagues = new ObservableCollection<League>();

            public ViewModel(ObservableCollection<League> leagues)
            {
                this.Leagues = leagues;
                foreach (League league in leagues)
                {
                    league.UpdateNeeded += League_UpdateNeeded;
                }
            }

            public ICommand DeleteCommand { get; set; }

            public ObservableCollection<League> Leagues
            {
                get
                {
                    return this.leagues;
                }

                set
                {
                    if (this.leagues != value)
                    {
                        this.leagues = value;
                        this.OnPropertyChanged("Leagues");
                    }
                }

            }

            private void League_UpdateNeeded(object sender, UpdateNeededEventArgs e)
            {
                switch (e.ActionToTake)
                {
                    case ActionToTake.CreateSibling:
                        this.Leagues.Add(new League("New League", new ObservableCollection<Division>()));
                        break;
                    case ActionToTake.Delete:
                        var leagueToRemove = sender as League;
                        this.Leagues.Remove(leagueToRemove);
                        break;
                    default:
                        break;
                }
            }
        }
        // << radtreeview-how-to-add-context-menu-block_1-cs

        // >> radtreeview-how-to-add-context-menu-block_4-cs
        public partial class MainWindow : Window
        {
            public void SetDataContext()
            {
                this.DataContext = this.SetUpViewModel();
            }
            private ViewModel SetUpViewModel()
            {
                var leagues = new ObservableCollection<League>();
                for (int i = 1; i <= 5; i++)
                {
                    var divisions = new ObservableCollection<Division>();
                    for (int j = 1; j <= 5; j++)
                    {
                        var division = new Division("Division " + j);
                        divisions.Add(division);
                    }

                    var league = new League("League " + i, divisions);
                    leagues.Add(league);
                }

                return new ViewModel(leagues);
            }
        }
        // << radtreeview-how-to-add-context-menu-block_4-cs

    }
}