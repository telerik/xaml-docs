using System;
using System.Windows;
using System.Data;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Carousel
{
    public partial class UsingRadcarouselCarouselDataBinding : Window
    {
        public UsingRadcarouselCarouselDataBinding()
        {
            this.InitializeComponent();

            // >> radcarousel-using-radcarousel-carousel-data-binding-example_1_setting_radcarousel_s_itemssource-cs
            var dataTable = GetDataTable();
            this.RadCarousel1.ItemsSource = dataTable;
            // << radcarousel-using-radcarousel-carousel-data-binding-example_1_setting_radcarousel_s_itemssource-cs

            // >> radcarousel-using-radcarousel-carousel-data-binding-example_2_providing_a_dataset_as_an_itemssource-cs
            var dataSet = dataTable.DataSet;
            this.RadCarousel1.ItemsSource = dataSet;
            // << radcarousel-using-radcarousel-carousel-data-binding-example_2_providing_a_dataset_as_an_itemssource-cs
        }

        private DataTable GetDataTable()
        {
            throw new NotImplementedException();
        }
    }

}