using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using Telerik.Charting;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;
using Telerik.Documents.Model.Drawing.Charts;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class PopulatingWithDataSeriesDatabinding : Window
    {

        public PopulatingWithDataSeriesDatabinding()
        {
            this.InitializeComponent();

        }

        // >> radchartview-populating-with-data-series-databinding-example_1_creating_viewmodel_class-cs
        public class Product
        {
            public string Name { get; set; }
            public int QuantitySold { get; set; }
        }
        public class ViewModel
        {
            public ObservableCollection<Product> Data { get; set; }
            Random rnd = new Random();
            public ViewModel()
            {
                Data = new ObservableCollection<Product>();
                GetData();
            }
            private void GetData()
            {
                for (int i = 0; i < 10; i++)
                {
                    Product product = new Product();
                    product.Name = "Product " + i;
                    product.QuantitySold = rnd.Next(10, 99);
                    Data.Add(product);
                }
            }
        }
        // << radchartview-populating-with-data-series-databinding-example_1_creating_viewmodel_class-cs

        // >> radchartview-populating-with-data-series-databinding-example_2_specifying_datacontext_of_the_mainwindow-cs
        public void SetDataContext()
        {
            this.DataContext = new ViewModel();
        }
        // << radchartview-populating-with-data-series-databinding-example_2_specifying_datacontext_of_the_mainwindow-cs

        class WraperClass
        {
            Telerik.Windows.Controls.ChartView.BarSeries barSeries;

            // >> radchartview-populating-with-data-series-databinding-example_4_binding_barseries_to_primitive_types-cs
            public void SetItemsSource()
            {
                barSeries.ItemsSource = new double[] { 20, 30, 50, 10, 60, 40, 20, 80 };
            }
            // << radchartview-populating-with-data-series-databinding-example_4_binding_barseries_to_primitive_types-cs
        }




        class WrapperClass
        {
            // >> radchartview-populating-with-data-series-databinding-example_8_creating_product_class-cs
            public class Product : ViewModelBase
            {
                public string Name { get; set; }
                private int _quantitySold;

                public int QuantitySold
                {
                    get { return _quantitySold; }
                    set
                    {
                        _quantitySold = value;
                        this.OnPropertyChanged("QuantitySold");
                    }
                }
            }
            // << radchartview-populating-with-data-series-databinding-example_8_creating_product_class-cs
        }


    }

    class Wrapper
    {
        Telerik.Windows.Controls.ChartView.BarSeries barSeries;

        public Wrapper()
        {
            // >> radchartview-populating-with-data-series-databinding-example_6_binding_barseries_in_code_behind-cs
            List<Product> dataSource = new List<Product>();
            dataSource.Add(new Product() { Name = "Product 1", QuantitySold = 5 });
            dataSource.Add(new Product() { Name = "Product 2", QuantitySold = 50 });
            dataSource.Add(new Product() { Name = "Product 3", QuantitySold = 8 });
            barSeries.CategoryBinding = new PropertyNameDataPointBinding() { PropertyName = "Name" };
            barSeries.ValueBinding = new GenericDataPointBinding<Product, double>() { ValueSelector = product => product.QuantitySold };
            barSeries.ItemsSource = dataSource;
            // << radchartview-populating-with-data-series-databinding-example_6_binding_barseries_in_code_behind-cs

            // >> radchartview-populating-with-data-series-databinding-example_7_binding_barseries_to_observablecollection-cs
            ObservableCollection<Product> products = new ObservableCollection<Product>();
            // fill collection
            barSeries.CategoryBinding = new PropertyNameDataPointBinding() { PropertyName = "Name" };
            barSeries.ValueBinding = new GenericDataPointBinding<Product, double>() { ValueSelector = product => product.QuantitySold };
            barSeries.ItemsSource = products;
            // << radchartview-populating-with-data-series-databinding-example_7_binding_barseries_to_observablecollection-cs
        }
        // >> radchartview-populating-with-data-series-databinding-example_5_creating_product_class-cs
        public class Product
        {
            public string Name
            {
                get;
                set;
            }
            public double QuantitySold
            {
                get;
                set;
            }
        }
        // << radchartview-populating-with-data-series-databinding-example_5_creating_product_class-cs
    }

    class Wrapper1
    {

    }


}