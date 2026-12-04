using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using System.Linq;

namespace WpfApplication.SamplesCS.TileView
{
    public partial class FeaturesPositioning : Window
    {
        public FeaturesPositioning()
        {
            this.InitializeComponent();
        }

        // >> radtileview-features-positioning-block_1-cs
        public class CustomerAccount : ViewModelBase
        {
            public string Name { get; set; }
            public string City { get; set; }
            public decimal Balance { get; set; }
            public string Description { get; set; }

            private int position;

            public int Position
            {
                get { return position; }
                set
                {
                    if (this.position != value)
                    {
                        this.position = value;
                        this.OnPropertyChanged("Position");
                    }
                }
            }
        }

        public class BankViewModel
        {
            private string LoremIpsumText = "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. ";
            public ObservableCollection<CustomerAccount> Customers { get; set; }

            public BankViewModel()
            {
                this.Customers = new ObservableCollection<CustomerAccount>();
                this.AddCustomers();
                this.SetPositionAccordingToBalance();
            }

            public void AddCustomers()
            {
                this.Customers.Add(new CustomerAccount()
                {
                    Name = "Michael Johnson",
                    City = "New York",
                    Balance = 1200,
                    Description = LoremIpsumText,
                });
                this.Customers.Add(new CustomerAccount()
                {
                    Name = "Alan Rickman",
                    City = "Boston",
                    Balance = 2500,
                    Description = LoremIpsumText,
                });
                this.Customers.Add(new CustomerAccount()
                {
                    Name = "Jesse Hernandez",
                    City = "Miami",
                    Balance = 5600,
                    Description = LoremIpsumText,
                });
                this.Customers.Add(new CustomerAccount()
                {
                    Name = "Mike Dunbar",
                    City = "Las Vegas",
                    Balance = 9000,
                    Description = LoremIpsumText,
                });
                this.Customers.Add(new CustomerAccount()
                {
                    Name = "John Waldner",
                    City = "Chicago",
                    Balance = 5800,
                    Description = LoremIpsumText,
                });
                this.Customers.Add(new CustomerAccount()
                {
                    Name = "Carla Archie",
                    City = "San Francisco",
                    Balance = 3600,
                    Description = LoremIpsumText,
                });
            }

            private void SetPositionAccordingToBalance()
            {
                var count = 0;
                var orderedCustomersByBalance = this.Customers.OrderByDescending(c => c.Balance);

                foreach (var customer in orderedCustomersByBalance)
                {
                    customer.Position = count++;
                }
            }
        }
        // << radtileview-features-positioning-block_1-cs

    }
}