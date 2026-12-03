using Telerik.Windows.Controls;
using System;
using System.Collections.ObjectModel;
using System.Windows;

namespace WpfApplication.SamplesCS.AutoCompleteBox
{
    public partial class PopulatingWithDataBindingToObject : Window
    {
        public PopulatingWithDataBindingToObject()
        {
            this.InitializeComponent();
        }

        // >> radautocompletebox-populating-with-data-binding-to-object-block_2-cs
        public class Country
        {
            public string Name { get; set; }
            public string Capital { get; set; }
        }
        // << radautocompletebox-populating-with-data-binding-to-object-block_2-cs

        // >> radautocompletebox-populating-with-data-binding-to-object-block_3-cs
        public class ViewModel
        {
            public ObservableCollection<Country> Countries { get; set; }
            public ViewModel()
            {
                this.Countries = new ObservableCollection<Country>()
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
            }
        }
        // << radautocompletebox-populating-with-data-binding-to-object-block_3-cs
    }
}