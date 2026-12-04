using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class GettingStartedGettingStarted2 : Window
    {
        public GettingStartedGettingStarted2()
        {
            this.InitializeComponent();
        }

        // >> radgridview-getting-started-getting-started2-example_3_simple_business_class-cs
        public class Club : INotifyPropertyChanged
        {
            public event PropertyChangedEventHandler PropertyChanged;

            private string name;
            private DateTime established;
            private int stadiumCapacity;

            public string Name
            {
                get { return this.name; }
                set
                {
                    if (value != this.name)
                    {
                        this.name = value;
                        this.OnPropertyChanged("Name");
                    }
                }
            }

            public DateTime Established
            {
                get { return this.established; }
                set
                {
                    if (value != this.established)
                    {
                        this.established = value;
                        this.OnPropertyChanged("Established");
                    }
                }
            }

            public int StadiumCapacity
            {
                get { return this.stadiumCapacity; }
                set
                {
                    if (value != this.stadiumCapacity)
                    {
                        this.stadiumCapacity = value;
                        this.OnPropertyChanged("StadiumCapacity");
                    }
                }
            }

            public Club(string name, DateTime established, int stadiumCapacity)
            {
                this.name = name;
                this.established = established;
                this.stadiumCapacity = stadiumCapacity;
            }

            protected virtual void OnPropertyChanged(PropertyChangedEventArgs args)
            {
                PropertyChangedEventHandler handler = this.PropertyChanged;
                if (handler != null)
                {
                    handler(this, args);
                }
            }

            private void OnPropertyChanged(string propertyName)
            {
                this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
            }
        }
        // << radgridview-getting-started-getting-started2-example_3_simple_business_class-cs

        // >> radgridview-getting-started-getting-started2-example_4_view_model_containing_observablecollection_of_sample_data-cs
        public class MyViewModel : ViewModelBase
        {
            private ObservableCollection<Club> clubs;

            public ObservableCollection<Club> Clubs
            {
                get
                {
                    if (this.clubs == null)
                    {
                        this.clubs = this.CreateClubs();
                    }

                    return this.clubs;
                }
            }

            private ObservableCollection<Club> CreateClubs()
            {
                ObservableCollection<Club> clubs = new ObservableCollection<Club>();
                Club club;

                club = new Club("Liverpool", new DateTime(1892, 1, 1), 45362);
                clubs.Add(club);

                club = new Club("Manchester Utd.", new DateTime(1878, 1, 1), 76212);
                clubs.Add(club);

                club = new Club("Chelsea", new DateTime(1905, 1, 1), 42055);
                clubs.Add(club);

                return clubs;
            }
        }
        // << radgridview-getting-started-getting-started2-example_4_view_model_containing_observablecollection_of_sample_data-cs

        // >> radgridview-getting-started-getting-started2-example_6_set_itemssource_in_code-cs
        public partial class Window1 : Window
        {
            public Window1()
            {
                InitializeComponent();
                this.gridView.ItemsSource = new MyViewModel().Clubs;
            }
        }
        // << radgridview-getting-started-getting-started2-example_6_set_itemssource_in_code-cs
    }
}