using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.PipsPager
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
        }

    }
}

namespace WpfApplication.SamplesCS.PipsPager.GettingStartedModels
{
    // >> radpipspager-getting-started-block_3-cs
    public class Person
    {
        public string Name { get; set; }
    }
    // << radpipspager-getting-started-block_3-cs

    // >> radpipspager-getting-started-block_4-cs
    public class MainViewModel
    {
        public MainViewModel()
        {
            this.People = new ObservableCollection<Person>
            {
                new Person() { Name = "Jack" },
                new Person() { Name = "Mike" },
                new Person() { Name = "Nick" }
            };
        }

        public ObservableCollection<Person> People { get; set; }
    }
    // << radpipspager-getting-started-block_4-cs
}