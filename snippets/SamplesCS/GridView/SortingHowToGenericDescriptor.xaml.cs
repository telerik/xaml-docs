using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Data;
using System.ComponentModel;
using System;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class SortingHowToGenericDescriptor : Window
    {
        public SortingHowToGenericDescriptor()
        {
            this.InitializeComponent();
        }

        // >> radgridview-sorting-how-to-generic-descriptor-example_2_create_a_generic_sortdescriptor-cs
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var descriptor = new SortDescriptor<Club, int>
            {
                SortingExpression = c => c.StadiumCapacity,
                SortDirection = ListSortDirection.Descending
            };

            this.clubsGrid.SortDescriptors.Add(descriptor);
        }
        // << radgridview-sorting-how-to-generic-descriptor-example_2_create_a_generic_sortdescriptor-cs
    }

    public class Club
    {
        public Club()
        { 
        }

        public Club(string name)
        {
            this.Name = name;
        }

        public DateTime Established { get; set; }
        public int StadiumCapacity { get; set; }
        public int Period { get; set; }
        public double FirstHalfSeasonNumberOfGoals { get;  set; }
        public double SecondHalfSeasonNumberOfGoals { get; set; }
        public string Name { get; internal set; }
    }
}