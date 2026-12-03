using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.TabControl
{
    public partial class PopulatingWithTabsPopulatingBindingToCollection : Window
    {
        public PopulatingWithTabsPopulatingBindingToCollection()
        {
            this.InitializeComponent();
        }

        // >> radtabcontrol-populating-with-tabs-populating-binding-to-collection-block_1-cs
        public class Person
        {
            public Person(string name, int age)
            {
                this.Name = name;
                this.Age = age;
            }
            public string Name { get; set; }
            public int Age { get; set; }
        }
        // << radtabcontrol-populating-with-tabs-populating-binding-to-collection-block_1-cs

        // >> radtabcontrol-populating-with-tabs-populating-binding-to-collection-block_3-cs
        public class ViewModel
        {
            public ViewModel()
            {
                this.Persons = new ObservableCollection<Person>();
                this.Persons.Add(new Person("Ivan", 23));
                this.Persons.Add(new Person("Stefan", 34));
                this.Persons.Add(new Person("Maria", 16));
                this.Persons.Add(new Person("Michael", 78));
            }
            public ObservableCollection<Person> Persons { get; set; }
        }
        // << radtabcontrol-populating-with-tabs-populating-binding-to-collection-block_3-cs

        // >> radtabcontrol-populating-with-tabs-populating-binding-to-collection-block_5-cs
        public void SetDataContext()
        {
            this.DataContext = new ViewModel();
        }
        // << radtabcontrol-populating-with-tabs-populating-binding-to-collection-block_5-cs

    }
}