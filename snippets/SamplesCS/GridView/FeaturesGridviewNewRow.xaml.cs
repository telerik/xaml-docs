using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class FeaturesGridviewNewRow : Window
    {
        public FeaturesGridviewNewRow()
        {
            this.InitializeComponent();            
        }        
    }

    // >> radgridview-features-gridview-new-row-defining_the_underlying_object_and_view_model-cs
    public class Person
    {
        //Expose an empty constructor to create a new row
        public Person()
        {
        }

        public string Name { get; set; }
        public int Age { get; set; }
        public string Country { get; set; }
    }

    public class MainViewModel
    {
        public MainViewModel()
        {
            this.People = new ObservableCollection<Person>()
                {
                    new Person() { Name = "Jack", Age = 25 },
                    new Person() { Name = "Nick", Age = 35 },
                    new Person() { Name = "Mike", Age = 45 },
                };
        }

        public ObservableCollection<Person> People { get; set; }
    }
    // << radgridview-features-gridview-new-row-defining_the_underlying_object_and_view_model-cs
}