using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using System.Windows.Data;
using System.ComponentModel;

namespace WpfApplication.SamplesCS.ListBox
{
    public partial class FeaturesVirtualizingwrappanel : Window
    {
        public FeaturesVirtualizingwrappanel()
        {
            this.InitializeComponent();
        }
    }

    namespace FeaturesVirtualizingwrappanelNS
    {
        public class Customer
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }

        // >> radlistbox-features-virtualizingwrappanel-block_1-cs
        public class ViewModel : ViewModelBase
        {
            private ObservableCollection<Customer> customers;
            private CollectionViewSource collectionViewSource = new CollectionViewSource();
            private ICollectionView customersView;

            public ViewModel()
            {
                this.Customers = new ObservableCollection<Customer>()
            {
                new Customer { Id = 1, Name = "Customer 1" },
                new Customer { Id = 2, Name = "Customer 2" },
                new Customer { Id = 3, Name = "Customer 3" },
                new Customer { Id = 4, Name = "Customer 4" },
                new Customer { Id = 5, Name = "Customer 5" }
            };

                this.collectionViewSource.Source = this.Customers;

                this.collectionViewSource.View.GroupDescriptions.Add(new PropertyGroupDescription("Name"));
                this.CustomersView = this.collectionViewSource.View;
            }

            public ObservableCollection<Customer> Customers
            {
                get { return this.customers; }
                set
                {
                    if (this.customers != value)
                    {
                        this.customers = value;
                        this.OnPropertyChanged(() => this.Customers);
                    }
                }
            }

            public ICollectionView CustomersView
            {
                get
                {
                    return this.customersView;
                }
                set
                {
                    if (this.customersView != value)
                    {
                        this.customersView = value;
                        this.OnPropertyChanged(() => this.CustomersView);
                    }
                }
            }
        }
        // << radlistbox-features-virtualizingwrappanel-block_1-cs
    }
}