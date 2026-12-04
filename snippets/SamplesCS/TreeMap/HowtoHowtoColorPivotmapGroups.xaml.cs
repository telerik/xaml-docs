using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using Telerik.Windows.Data;
using static WpfApplication.SamplesCS.TreeMap.GettingStartedGettingStartedPivotmap;

namespace WpfApplication.SamplesCS.TreeMap
{
    public partial class HowtoHowtoColorPivotmapGroups : Window
    {
        public HowtoHowtoColorPivotmapGroups()
        {
            this.InitializeComponent();
        }

        // >> radtreemap-howto-howto-color-pivotmap-groups-block_1-cs
        public class MovieInfo
        {
            public string Genre { get; set; }
            public string Title { get; set; }
            public double GrossSales { get; set; }
        }
        // << radtreemap-howto-howto-color-pivotmap-groups-block_1-cs

        // >> radtreemap-howto-howto-color-pivotmap-groups-block_2-cs
        public class MainViewModel
        {
            public ObservableCollection<MovieInfo> Data { get; set; }
            public MainViewModel()
            {
                Data = GetData();
            }

            public ObservableCollection<MovieInfo> GetData()
            {
                ObservableCollection<MovieInfo> movies = new ObservableCollection<MovieInfo>()
            {
                new MovieInfo() { Genre = "Adventure", Title = "Toy Story 3", GrossSales = 415004880 },
                new MovieInfo() { Genre = "Adventure", Title = "Iron Man 3", GrossSales = 409013994 },
                new MovieInfo() { Genre = "Adventure", Title = "Tangled", GrossSales = 200821936 },
                new MovieInfo() { Genre = "Adventure", Title = "The Karate Kid", GrossSales = 176591618 },
                new MovieInfo() { Genre = "Action", Title = "Avatar", GrossSales = 760507625 },
                new MovieInfo() { Genre = "Action", Title = "Sherlock Holmes", GrossSales = 186848418 },
                new MovieInfo() { Genre = "Action", Title = "Red", GrossSales = 130380162 },
                new MovieInfo() { Genre = "Comedy", Title = "Despicable Me 3", GrossSales = 264624300 },
                new MovieInfo() { Genre = "Comedy", Title = "Easy A", GrossSales = 158401464 },
                new MovieInfo() { Genre = "Comedy", Title = "Superbad", GrossSales = 61979680 },
                new MovieInfo() { Genre = "Comedy", Title = "Date Night", GrossSales = 121463226 },
                new MovieInfo() { Genre = "Horror", Title = "The Ring", GrossSales = 129128133 },
                new MovieInfo() { Genre = "Horror", Title = "The Grudge", GrossSales = 110359362 },
            };
                return movies;
            }
        }
        // << radtreemap-howto-howto-color-pivotmap-groups-block_2-cs

    }

    // >> radtreemap-howto-howto-color-pivotmap-groups-block_4-cs
    public class MyConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var group = value as GroupingImpl<string, MovieInfo>;
            if (group != null)
            {
                if (group.Name.ToString() == "Adventure")
                {
                    return Brushes.Bisque;
                }
                else if (group.Name.ToString() == "Action")
                {
                    return Brushes.SkyBlue;
                }
                else if (group.Name.ToString() == "Comedy")
                {
                    return Brushes.MediumTurquoise;
                }
                else if (group.Name.ToString() == "Horror")
                {
                    return Brushes.IndianRed;
                }
            }

            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    // << radtreemap-howto-howto-color-pivotmap-groups-block_4-cs

    public partial class HowtoHowtoColorPivotmapGroups
    {
        // >> radtreemap-howto-howto-color-pivotmap-groups-block_5-cs
        public partial class MainWindow : Window
        {
            public MainWindow()
            {
                InitializeComponent();
                this.DataContext = new MainViewModel();
            }
        }
        // << radtreemap-howto-howto-color-pivotmap-groups-block_5-cs

        partial class MainWindow
        {
            private void InitializeComponent() { }
        }

    }
}