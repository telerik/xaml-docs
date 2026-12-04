using System;
using System.Collections.ObjectModel;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.AutoCompleteBox
{
    public partial class MainWindow : Window
    {
        RadAutoCompleteBox AutoComplete = new RadAutoCompleteBox();
        // >> radautocompletebox-getting-started-example_1_creating_a_radautocompletebox_in_code_behind-cs
        RadAutoCompleteBox autoCompleteBox = new RadAutoCompleteBox();
        // << radautocompletebox-getting-started-example_1_creating_a_radautocompletebox_in_code_behind-cs

        // >> radautocompletebox-getting-started-example_2_set_radautocompletebox_s_itemssource-cs
        public MainWindow()
        {
            InitializeComponent();
            var countries = new ObservableCollection<Country>()
                {
                    new Country() { Name = "Australia", Capital = "Canberra" },
                    new Country() { Name = "Bulgaria", Capital = "Sofia" },
                    new Country() { Name = "Canada", Capital = "Ottawa" },
                    new Country() { Name = "Denmark", Capital = "Copenhagen" },
                    new Country() { Name = "France", Capital = "Paris" },
                    new Country() { Name = "Germany", Capital = "Berlin" },
                    new Country() { Name = "India", Capital = "New Delhi" },
                    new Country() { Name = "Italy", Capital = "Rome" },
                    new Country() { Name = "Norway", Capital = "Oslo" },
                    new Country() { Name = "Russia", Capital = "Moscow" },
                    new Country() { Name = "Spain ", Capital = "Madrid" },
                    new Country() { Name = "United Kingdom", Capital = "London" },
                    new Country() { Name = "United States", Capital = "Washington, D.C." },
                };

            this.AutoComplete.ItemsSource = countries;
        }


        // << radautocompletebox-getting-started-example_2_set_radautocompletebox_s_itemssource-cs

        private class Country
        {
            public Country()
            {
            }

            public string Name { get; set; }
            public string Capital { get; set; }
        }
    }
}