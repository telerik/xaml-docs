using System;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.PropertyGrid
{
    public partial class FeaturesNestedProperties : Window
    {
        public FeaturesNestedProperties()
        {
            this.InitializeComponent();
            // >> radpropertygrid-features-nested-properties-block_1-cs
            this.DataContext = new Order()
            {
                OrderDate = new DateTime(1996, 7, 5),
                ShippedDate = new DateTime(1996, 8, 16),
                ShipAddress = "Luisenstr. 48",
                ShipCountry = "Germany",
                ShipName = "Toms Spezialitaten",
                ShipPostalCode = "44087",
                Employee = new Employee()
                {
                    FirstName = "Nancy",
                    LastName = "Davolio",
                    Title = "Sales Representative",
                    HomePhone = "(206) 555-9857",
                    Department = new Department()
                    {
                        Country = "USA",
                        ID = 1
                    }
                },
            };
            // << radpropertygrid-features-nested-properties-block_1-cs
        }

        private class Order
        {
            public Order()
            {
            }

            public DateTime OrderDate { get; set; }
            public DateTime ShippedDate { get; set; }
            public string ShipAddress { get; set; }
            public string ShipCountry { get; set; }
            public string ShipName { get; set; }
            public string ShipPostalCode { get; set; }
            public object Employee { get; set; }
        }

        private class Employee
        {
            public Employee()
            {
            }

            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Title { get; set; }
            public string HomePhone { get; set; }
            public object Department { get; set; }
        }

        private class Department
        {
            public Department()
            {
            }

            public string Country { get; set; }
            public int ID { get; set; }
        }
    }
}