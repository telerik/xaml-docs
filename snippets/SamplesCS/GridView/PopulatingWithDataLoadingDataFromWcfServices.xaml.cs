using PopulatingWithDataLoadingDataFromWcfServices.DummyNamespace;
using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Windows;
using Telerik.Windows.Controls;
using WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToWcfServiceModel;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class PopulatingWithDataLoadingDataFromWcfServices : Window
    {
        public ObservableCollection<Customer> Customers
        {
            get;
            set;
        }

        public PopulatingWithDataLoadingDataFromWcfServices()
        {
            this.InitializeComponent();

            // >> radgridview-populating-with-data-loading-data-from-wcf-services-block_4-cs
            this.radGridView.ItemsSource = serviceClient.LoadCustomers();
            // << radgridview-populating-with-data-loading-data-from-wcf-services-block_4-cs

            // >> radgridview-populating-with-data-loading-data-from-wcf-services-block_7-cs
            serviceClient.LoadCustomersCompleted += new EventHandler<LoadCustomersCompletedEventArgs>(serviceClient_LoadCustomersCompleted);
            serviceClient.LoadCustomersAsync();
            // << radgridview-populating-with-data-loading-data-from-wcf-services-block_7-cs

            // >> radgridview-populating-with-data-loading-data-from-wcf-services-block_8-cs
            foreach (Customer c in serviceClient.LoadCustomers())
            {
                this.Customers.Add(c);
            }
            // << radgridview-populating-with-data-loading-data-from-wcf-services-block_8-cs

        }

        // >> radgridview-populating-with-data-loading-data-from-wcf-services-block_2-cs
        WcfServiceClient serviceClient = new WcfServiceClient();
        // << radgridview-populating-with-data-loading-data-from-wcf-services-block_2-cs

        // >> radgridview-populating-with-data-loading-data-from-wcf-services-block_3-cs
        private void BeginRequest()
        {
            serviceClient.LoadCustomersCompleted += new EventHandler<LoadCustomersCompletedEventArgs>(serviceClient_LoadCustomersCompleted);
            serviceClient.LoadCustomersAsync();
        }

        private void serviceClient_LoadCustomersCompleted(object sender, LoadCustomersCompletedEventArgs e)
        {
            var customers = e.Result;
            this.radGridView.ItemsSource = customers;
        }
        // << radgridview-populating-with-data-loading-data-from-wcf-services-block_3-cs


        private void serviceClient_LoadCustomersCompleted2(object sender, LoadCustomersCompletedEventArgs e)
        {
            // >> radgridview-populating-with-data-loading-data-from-wcf-services-block_10-cs
            if (e.Error == null && e.Result != null)
            {
                foreach (Customer c in e.Result)
                {
                    this.Customers.Add(c);
                }
            }
            // << radgridview-populating-with-data-loading-data-from-wcf-services-block_10-cs
        }
    }

    // >> radgridview-populating-with-data-loading-data-from-wcf-services-block_5-cs
    public class NorthwindDataSource
    {
    }
    // << radgridview-populating-with-data-loading-data-from-wcf-services-block_5-cs

    public class LoadCustomersCompletedEventArgs : EventArgs
    {
        public string Error { get; set; }
        public IEnumerable Result { get; set; }
    }

    public class WcfServiceClient
    {
        public EventHandler<LoadCustomersCompletedEventArgs> LoadCustomersCompleted { get; internal set; }

        internal IEnumerable LoadCustomers()
        {
            throw new NotImplementedException();
        }

        internal void LoadCustomersAsync()
        {
            throw new NotImplementedException();
        }
    }
}

namespace PopulatingWithDataLoadingDataFromWcfServices.DummyNamespace
{
    // >> radgridview-populating-with-data-loading-data-from-wcf-services-block_6-cs
    public class NorthwindDataSource
    {
        private SampleWcfServiceClient serviceClient;
        public NorthwindDataSource()
        {
            serviceClient = new SampleWcfServiceClient();
            this.Customers = new ObservableCollection<Customer>();
        }
        public ObservableCollection<Customer> Customers
        {
            get;
            set;
        }
    }
    // << radgridview-populating-with-data-loading-data-from-wcf-services-block_6-cs

    public class Customer
    {

    }
}