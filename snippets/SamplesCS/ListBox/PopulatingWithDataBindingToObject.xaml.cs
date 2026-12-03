using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.ListBox
{
    public partial class PopulatingWithDataBindingToObject : Window
    {
        public PopulatingWithDataBindingToObject()
        {
            this.InitializeComponent();
        }
    }

    namespace PopulatingWithDataBindingToObjectNS
    {
        // >> radlistbox-populating-with-data-binding-to-object-block_2-cs
        public class Customer
        {
            public string Name { get; set; }
            public string City { get; set; }
            public string Phone { get; set; }
            public Customer(string name, string city, string phone)
            {
                this.Name = name;
                this.City = city;
                this.Phone = phone;
            }
        }
        // << radlistbox-populating-with-data-binding-to-object-block_2-cs

        // >> radlistbox-populating-with-data-binding-to-object-block_3-cs
        public class CustomerViewModel
        {
            public ObservableCollection<Customer> Customers { get; set; }
            public CustomerViewModel()
            {
                this.Customers = new ObservableCollection<Customer>()
            {
                new Customer("Maria Anders", "Berlin", "030-0074321"),
                new Customer("Lino Rodriguez", "Lisbon", "(1) 354-2534"),
                new Customer("Yoshi Tannamuri", "Vancouver","(604) 555-3392"),
                new Customer("Renate Messner","Frankfurt a.M.","069-0245984"),
                new Customer("Paolo Accorti","Torino","011-4988260"),
                new Customer("Philip Cramer","Brandenburg","0555-09876")
            };
            }
        }
        // << radlistbox-populating-with-data-binding-to-object-block_3-cs
    }
}