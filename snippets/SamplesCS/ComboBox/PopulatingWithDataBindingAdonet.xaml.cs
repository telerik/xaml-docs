using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Linq;
using System.Collections.ObjectModel;
#if NETFRAMEWORK
using System.Data.Services.Client;
#else
using Microsoft.OData.Client;
#endif
using System.Collections.Generic;

namespace WpfApplication.SamplesCS.ComboBox
{
    public partial class PopulatingWithDataBindingAdonet : Window
    {
        private ObservableCollection<Products> products;

        public ObservableCollection<Products> Products
        {
            get { return products; }
            set { products = value; }
        }

        public PopulatingWithDataBindingAdonet()
        {
            this.InitializeComponent();
            List<Products> products = new List<Products>();
            NorthwindEntities northwindEntity = new NorthwindEntities(new Uri("asd"));
            // >> radcombobox-populating-with-data-binding-adonet-the_end_result_with_the_data_fetched_from_the_service-cs
            foreach (Products p in northwindEntity.Products.Execute())
            {
                this.Products.Add(p);
            }
            // << radcombobox-populating-with-data-binding-adonet-the_end_result_with_the_data_fetched_from_the_service-cs

            // >> radcombobox-populating-with-data-binding-adonet-the_end_result_with_the_data_fetched_from_the_service-cs
            northwindEntity.Products.BeginExecute(
               (IAsyncResult result) => EntitiesLoaded<Products>(result, this.Products),
               northwindEntity.Products);
            // << radcombobox-populating-with-data-binding-adonet-the_end_result_with_the_data_fetched_from_the_service-cs
        }

        // >> radcombobox-populating-with-data-binding-adonet-block_2-cs
        NorthwindEntities dbContext = new NorthwindEntities(new Uri("Enter your service address here"));
        // << radcombobox-populating-with-data-binding-adonet-block_2-cs

        // >> radcombobox-populating-with-data-binding-adonet-block_3-cs
        private void BeginRequest()
        {
            DataServiceQuery<Products> query = dbContext.CreateQuery<Products>("Products");
            query.BeginExecute(RequestCompleted, query);
        }

        private void RequestCompleted(IAsyncResult asyncResult)
        {
            DataServiceQuery<Products> query = asyncResult.AsyncState as DataServiceQuery<Products>;
            var products = query.EndExecute(asyncResult).ToList();
            this.radComboBox.ItemsSource = products;
        }
        // << radcombobox-populating-with-data-binding-adonet-block_3-cs

        private void UseProductsExecute()
        {
            // >> radcombobox-populating-with-data-binding-adonet-block_4-cs
            this.radComboBox.ItemsSource = dbContext.Products.Execute();
            // << radcombobox-populating-with-data-binding-adonet-block_4-cs
        }

#if false
        // >> radcombobox-populating-with-data-binding-adonet-the_end_result_with_the_data_fetched_from_the_service-cs
        public class NorthwindDataSource
        {
        }
        // << radcombobox-populating-with-data-binding-adonet-the_end_result_with_the_data_fetched_from_the_service-cs
#endif





        // >> radcombobox-populating-with-data-binding-adonet-the_end_result_with_the_data_fetched_from_the_service-cs
        private static void EntitiesLoaded<T>(IAsyncResult result, Collection<T> entities)
        {
            DataServiceQuery<T> query = result.AsyncState as DataServiceQuery<T>;
            foreach (T entity in query.EndExecute(result))
            {
                entities.Add(entity);
            }
        }
        // << radcombobox-populating-with-data-binding-adonet-the_end_result_with_the_data_fetched_from_the_service-cs


    }
    // >> radcombobox-populating-with-data-binding-adonet-the_end_result_with_the_data_fetched_from_the_service-cs
    public class NorthwindDataSource
    {
        private static NorthwindEntities northwindEntity;

        public NorthwindDataSource()
        {
            northwindEntity = new NorthwindEntities(new Uri("Enter your service address here"));
            this.Products = new ObservableCollection<Products>();
        }

        public ObservableCollection<Products> Products
        {
            get;
            set;
        }
    }
    // << radcombobox-populating-with-data-binding-adonet-the_end_result_with_the_data_fetched_from_the_service-cs
}