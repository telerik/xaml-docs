using Telerik.Windows.Controls;
using System.Windows.Controls;
using System.Collections.Generic;

namespace WpfApplication.SamplesCS.DataForm
{
    public partial class LookupValuesSample : UserControl
    {
        public LookupValuesSample()
        {
            this.InitializeComponent();
            this.SetItemsSource();
        }

        private void SetItemsSource()
        {
            // >> raddataform-how-to-raddatafor-edit-lookup-values-with-radcombobox-example_2_set_the_itemssource-cs
            InitializeComponent();
            List<Person> persons = new List<Person>();
            // A sample list of source objects for the RadDataForm. 
            persons.Add(new Person() { FirstName = "John", LastName = "Smith", CountryID = 1 });
            persons.Add(new Person() { FirstName = "Angelo", LastName = "Romano", CountryID = 2 });
            persons.Add(new Person() { FirstName = "Jean", LastName = "Michel", CountryID = 3 });
            this.RadDataForm1.ItemsSource = persons;
            // << raddataform-how-to-raddatafor-edit-lookup-values-with-radcombobox-example_2_set_the_itemssource-cs
        }
    }
}
