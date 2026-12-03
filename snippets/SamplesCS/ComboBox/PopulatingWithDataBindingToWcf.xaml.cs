using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.ComboBox
{
    public partial class PopulatingWithDataBindingToWcf : Window
    {
        public ObservableCollection<Products> Products
        {
            get;
            protected set;
        }

        public PopulatingWithDataBindingToWcf()
        {
            this.InitializeComponent();
            this.Products = new ObservableCollection<Products>();

            // >> radcombobox-populating-with-data-binding-to-wcf-the_end_result_with_the_data_fetched_from_the_service-cs
            foreach (Products p in serviceClient.GetProducts())
            {
                this.Products.Add(p);
            }
            // << radcombobox-populating-with-data-binding-to-wcf-the_end_result_with_the_data_fetched_from_the_service-cs
        }

        // >> radcombobox-populating-with-data-binding-to-wcf-block_2-cs
        ComboBoxWcfServiceClient serviceClient = new ComboBoxWcfServiceClient();
        // << radcombobox-populating-with-data-binding-to-wcf-block_2-cs

#if false
        // >> radcombobox-populating-with-data-binding-to-wcf-block_3-cs
        private void BeginRequest()
        {
        	serviceClient.GetProductsCompleted += new EventHandler<GetProductsCompletedEventArgs>( serviceClient_GetProductsCompleted );
        	serviceClient.GetProductsAsync();
        }
        private void serviceClient_GetProductsCompleted( object sender, GetProductsCompletedEventArgs e )
        {
        	radComboBox.ItemsSource = e.Result;
        }
        // << radcombobox-populating-with-data-binding-to-wcf-block_3-cs
#endif

        // >> radcombobox-populating-with-data-binding-to-wcf-block_4-cs
        private void BeginRequest()
        {
            this.radComboBox.ItemsSource = serviceClient.GetProducts();
        }
        // << radcombobox-populating-with-data-binding-to-wcf-block_4-cs

#if false
        // >> radcombobox-populating-with-data-binding-to-wcf-the_end_result_with_the_data_fetched_from_the_service-cs
        public class NorthwindDataSource
        {
        }
        // << radcombobox-populating-with-data-binding-to-wcf-the_end_result_with_the_data_fetched_from_the_service-cs
#endif

        // >> radcombobox-populating-with-data-binding-to-wcf-the_end_result_with_the_data_fetched_from_the_service-cs
        public class NorthwindDataSource
        {
            private ComboBoxWcfServiceClient serviceClient;

            public NorthwindDataSource()
            {
                this.Products = new ObservableCollection<Products>();
                this.serviceClient = new ComboBoxWcfServiceClient();
            }

            public ObservableCollection<Products> Products
            {
                get;
                protected set;
            }
        }
        // << radcombobox-populating-with-data-binding-to-wcf-the_end_result_with_the_data_fetched_from_the_service-cs

        private void SubscribeToGetProductsCompleted()
        {
            // >> radcombobox-populating-with-data-binding-to-wcf-the_end_result_with_the_data_fetched_from_the_service-cs
            this.serviceClient.GetProductsCompleted += new EventHandler<GetProductsCompletedEventArgs>(serviceClient_GetProductsCompleted);
            this.serviceClient.GetProductsAsync();
            // << radcombobox-populating-with-data-binding-to-wcf-the_end_result_with_the_data_fetched_from_the_service-cs
        }

        // >> radcombobox-populating-with-data-binding-to-wcf-the_end_result_with_the_data_fetched_from_the_service-cs
        private void serviceClient_GetProductsCompleted(object sender, GetProductsCompletedEventArgs e)
        {
            foreach (Products p in e.Result)
            {
                this.Products.Add(p);
            }
        }
        // << radcombobox-populating-with-data-binding-to-wcf-the_end_result_with_the_data_fetched_from_the_service-cs

    }
}