using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Data;
using System.Collections.Generic;

namespace WpfApplication.SamplesCS.DataForm
{
    public partial class HowToRaddataforEditLookupValuesWithRadcombobox : Window
    {
        public HowToRaddataforEditLookupValuesWithRadcombobox()
        {
            this.InitializeComponent();
        }

        // >> raddataform-how-to-raddatafor-edit-lookup-values-with-radcombobox-example_4_handling_the_autogeneratingfield_event-cs
        private void RadDataForm_AutoGeneratingField(object sender, Telerik.Windows.Controls.Data.DataForm.AutoGeneratingFieldEventArgs e)
        {
            if (e.PropertyName == "CountryID")
            {
                e.DataField = new DataFormComboBoxField()
                {
                    ItemsSource = CountriesService.GetCountries(),
                    SelectedValuePath = "ID",
                    DisplayMemberPath = "Name",
                    DataMemberBinding = new Binding("CountryID") { Mode = BindingMode.TwoWay }
                };
            }
        }
        // << raddataform-how-to-raddatafor-edit-lookup-values-with-radcombobox-example_4_handling_the_autogeneratingfield_event-cs
    }

    // >> raddataform-how-to-raddatafor-edit-lookup-values-with-radcombobox-example_1_creating_the_person_and_country_classes-cs
    public class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int CountryID { get; set; }
    }
    public class Country
    {
        public int ID { get; set; }
        public string Name { get; set; }
    }
    // << raddataform-how-to-raddatafor-edit-lookup-values-with-radcombobox-example_1_creating_the_person_and_country_classes-cs

    // >> raddataform-how-to-raddatafor-edit-lookup-values-with-radcombobox-example_3_creating_a_countriesservice_class_with_a_static_getcountries_method-cs
    public class CountriesService
    {
        public static List<Country> GetCountries()
        {
            List<Country> countries = new List<Country>();
            countries.Add(new Country() { ID = 1, Name = "USA" });
            countries.Add(new Country() { ID = 2, Name = "Italy" });
            countries.Add(new Country() { ID = 3, Name = "France" });
            countries.Add(new Country() { ID = 4, Name = "Canada" });
            return countries;
        }
    }
    // << raddataform-how-to-raddatafor-edit-lookup-values-with-radcombobox-example_3_creating_a_countriesservice_class_with_a_static_getcountries_method-cs

    // >> raddataform-how-to-raddatafor-edit-lookup-values-with-radcombobox-example_6_defining_the_countries_and_persons_collections_in_the_viewmodel-cs
    public class MyViewModel
    {
        private List<Country> countries;
        private List<Person> persons;
        public List<Country> Countries
        {
            get
            {
                if (this.countries == null)
                {
                    this.countries = CountriesService.GetCountries();
                }
                return this.countries;
            }
        }
        public List<Person> Persons
        {
            get
            {
                if (this.persons == null)
                {
                    List<Person> persons = new List<Person>();
                    persons.Add(new Person() { FirstName = "John", LastName = "Smith", CountryID = 1 });
                    persons.Add(new Person() { FirstName = "Angelo", LastName = "Romano", CountryID = 2 });
                    persons.Add(new Person() { FirstName = "Jean", LastName = "Michel", CountryID = 3 });
                    this.persons = persons;
                }
                return this.persons;
            }
        }
    }
    // << raddataform-how-to-raddatafor-edit-lookup-values-with-radcombobox-example_6_defining_the_countries_and_persons_collections_in_the_viewmodel-cs
}