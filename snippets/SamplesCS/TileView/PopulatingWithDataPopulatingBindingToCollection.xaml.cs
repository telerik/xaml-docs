using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.TileView
{
    public partial class PopulatingWithDataPopulatingBindingToCollection : Window
    {
        public PopulatingWithDataPopulatingBindingToCollection()
        {
            this.InitializeComponent();
            // >> radtileview-populating-with-data-populating-binding-to-collection-block_5-cs
            this.DataContext = new BankViewModel();
            // << radtileview-populating-with-data-populating-binding-to-collection-block_5-cs
        }
    }
    // >> radtileview-populating-with-data-populating-binding-to-collection-block_1-cs
    public class CustomerAccount
    {
        public string Name { get; set; }
        public string City { get; set; }
        public string Description { get; set; }
    }
    // << radtileview-populating-with-data-populating-binding-to-collection-block_1-cs

    // >> radtileview-populating-with-data-populating-binding-to-collection-block_3-cs
    public class BankViewModel
    {
        public ObservableCollection<CustomerAccount> Customers { get; set; }

        public BankViewModel()
        {
            this.Customers = new ObservableCollection<CustomerAccount>();
            this.AddCustomers();
        }

        public void AddCustomers()
        {
            this.Customers.Add(new CustomerAccount()
            {
                Name = "Michael Johnson",
                City = "New York",
                Description = "Lorem ipsum dolor sit amet ..."
            });
            this.Customers.Add(new CustomerAccount()
            {
                Name = "Alan Rickman",
                City = "Boston",
                Description = "Lorem ipsum dolor sit amet ..."
            });
        }
    }
    // << radtileview-populating-with-data-populating-binding-to-collection-block_3-cs
}