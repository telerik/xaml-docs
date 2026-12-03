using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.ObjectModel;
using Microsoft.OData.Client;
using System.Linq;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class PopulatingWithDataLoadingDataFromAdonetServices : Window
    {
        public class Customer
        {
        }

        public class NorthwindEntities
        {
            public NorthwindEntities()
            {
            }

            public NorthwindEntities(Uri serviceRoot)
            {
            }

            public DataServiceQuery<Customer> Customers
            {
                get { return new DataServiceQuery<Customer>(null, null); }
            }

            public DataServiceQuery<T> CreateQuery<T>(string entitySetName)
            {
                return new DataServiceQuery<T>(null, null);
            }
        }

        public PopulatingWithDataLoadingDataFromAdonetServices()
        {
            this.InitializeComponent();

            // >> radgridview-populating-with-data-loading-data-from-adonet-services-block_5-cs
            this.radGridView.ItemsSource = dbContext.Customers.Execute().ToList();
            // << radgridview-populating-with-data-loading-data-from-adonet-services-block_5-cs
        }

        // >> radgridview-populating-with-data-loading-data-from-adonet-services-block_2-cs
        NorthwindEntities dbContext = new NorthwindEntities(new Uri("GridViewDataService.svc", UriKind.Relative));
        // << radgridview-populating-with-data-loading-data-from-adonet-services-block_2-cs

        // >> radgridview-populating-with-data-loading-data-from-adonet-services-block_3-cs
        NorthwindEntities dbContext2 = new NorthwindEntities(new Uri("Enter your service address here"));
        // << radgridview-populating-with-data-loading-data-from-adonet-services-block_3-cs

        // >> radgridview-populating-with-data-loading-data-from-adonet-services-block_4-cs
        private void BeginRequest()
        {
            DataServiceQuery<Customer> query = dbContext.CreateQuery<Customer>("Customers");
            query.BeginExecute(RequestCompleted, query);
        }

        private void RequestCompleted(IAsyncResult asyncResult)
        {
            DataServiceQuery<Customer> query = asyncResult.AsyncState as DataServiceQuery<Customer>;
            var customers = query.EndExecute(asyncResult).ToList();
            this.radGridView.ItemsSource = customers;
        }
        // << radgridview-populating-with-data-loading-data-from-adonet-services-block_4-cs    

       

        // >> radgridview-populating-with-data-loading-data-from-adonet-services-block_7-cs
        public class NorthwindDataSource
        {
            private static NorthwindEntities northwindEntity;
           
            public NorthwindDataSource()
            {
                northwindEntity = new NorthwindEntities(new Uri("GridViewDataService.svc", UriKind.Relative));
                this.Customers = new ObservableCollection<Customer>();
            }

            public ObservableCollection<Customer> Customers
            {
                get;
                set;
            }
        }
        // << radgridview-populating-with-data-loading-data-from-adonet-services-block_7-cs
        
        public ObservableCollection<Customer> Customers { get; set; }

        public void DummyMethod()
        {
            var northwindEntity = new NorthwindEntities();

            // >> radgridview-populating-with-data-loading-data-from-adonet-services-block_9-cs
            northwindEntity.Customers.BeginExecute(
                (IAsyncResult result) => EntitiesLoaded<Customer>(result, this.Customers),
                northwindEntity.Customers);
            // << radgridview-populating-with-data-loading-data-from-adonet-services-block_9-cs

            // >> radgridview-populating-with-data-loading-data-from-adonet-services-block_10-cs
            foreach (Customer c in northwindEntity.Customers.Execute())
            {
                this.Customers.Add(c);
            }
            // << radgridview-populating-with-data-loading-data-from-adonet-services-block_10-cs
        }

        // >> radgridview-populating-with-data-loading-data-from-adonet-services-block_11-cs
        private static void EntitiesLoaded<T>(IAsyncResult result, Collection<T> entities)
        {
            DataServiceQuery<T> query = result.AsyncState as DataServiceQuery<T>;
            foreach (T entity in query.EndExecute(result))
            {
                entities.Add(entity);
            }
        }
        // << radgridview-populating-with-data-loading-data-from-adonet-services-block_11-cs
    }
}

namespace PopulatingWithDataLoadingDataFromAdonetServices.DummyNamespace1
{
    // >> radgridview-populating-with-data-loading-data-from-adonet-services-block_6-cs
    public class NorthwindDataSource
    {
    }
    // << radgridview-populating-with-data-loading-data-from-adonet-services-block_6-cs
}
namespace PopulatingWithDataLoadingDataFromAdonetServices.DummyNamespace2
{
    public class Customer
    {
    }

    public class NorthwindEntities
    {
        public NorthwindEntities()
        {
        }

        public NorthwindEntities(Uri serviceRoot)
        {
        }

        public DataServiceQuery<Customer> Customers
        {
            get { return new DataServiceQuery<Customer>(null, null); }
        }

        public DataServiceQuery<T> CreateQuery<T>(string entitySetName)
        {
            return new DataServiceQuery<T>(null, null);
        }
    }

    // >> radgridview-populating-with-data-loading-data-from-adonet-services-block_8-cs
    public class NorthwindDataSource
    {
        private static NorthwindEntities northwindEntity;

        public NorthwindDataSource()
        {
            northwindEntity = new NorthwindEntities(new Uri("Enter your service address here"));
            this.Customers = new ObservableCollection<Customer>();
        }

        public ObservableCollection<Customer> Customers
        {
            get;
            set;
        }
    }
    // << radgridview-populating-with-data-loading-data-from-adonet-services-block_8-cs
}