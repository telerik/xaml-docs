using System;
using System.Collections.ObjectModel;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.AutoCompleteBox
{
    public partial class StylesAndTemplatesTextboxstyle : Window
    {
        public StylesAndTemplatesTextboxstyle()
        {
            this.InitializeComponent();
        }

        // >> radautocompletebox-styles-and-templates-textboxstyle-example_1_create_an_objects_class-cs
        public class Country
        {
            public string Name { get; set; }
            public string Capital { get; set; }
        }
        // << radautocompletebox-styles-and-templates-textboxstyle-example_1_create_an_objects_class-cs

        // >> radautocompletebox-styles-and-templates-textboxstyle-example_2_create_the_viewmodel-cs
        public class MyViewModel : ViewModelBase
        {
            private ObservableCollection<Country> countries;
            public ObservableCollection<Country> Countries
            {
                get
                {
                    if (this.countries == null)
                    {
                        this.countries = new ObservableCollection<Country>();
                        this.countries.Add(new Country() { Name = "Australia", Capital = "Canberra" });
                        this.countries.Add(new Country() { Name = "Bulgaria", Capital = "Sofia" });
                        this.countries.Add(new Country() { Name = "Canada", Capital = "Ottawa" });
                        this.countries.Add(new Country() { Name = "Denmark", Capital = "Copenhagen" });
                        this.countries.Add(new Country() { Name = "France", Capital = "Paris" });
                        this.countries.Add(new Country() { Name = "Germany", Capital = "Berlin" });
                        this.countries.Add(new Country() { Name = "India", Capital = "New Delhi" });
                        this.countries.Add(new Country() { Name = "Italy", Capital = "Rome" });
                        this.countries.Add(new Country() { Name = "Norway", Capital = "Oslo" });
                        this.countries.Add(new Country() { Name = "Russia", Capital = "Moscow" });
                        this.countries.Add(new Country() { Name = "Spain", Capital = "Madrid" });
                        this.countries.Add(new Country() { Name = "United Kingdom", Capital = "London" });
                        this.countries.Add(new Country() { Name = "United States", Capital = "Washington, D.C." });
                    }
                    return countries;
                }
            }
        }
        // << radautocompletebox-styles-and-templates-textboxstyle-example_2_create_the_viewmodel-cs
    }
}