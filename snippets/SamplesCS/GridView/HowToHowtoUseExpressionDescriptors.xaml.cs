using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Data;
using WpfApplication.SamplesCS.ChartView;

namespace WpfApplication.SamplesCS.GridView
{
    public class OrderDetails
    {
        public double UnitPrice { get; set; }
        public int Quantity { get; set; }
        public Product Product { get; internal set; }
    }

    public class Order
    {
        public List<OrderDetails> Details { get; set; }       
        public Product Product { get; set; }
        public object CustomerID { get; internal set; }
    }

    public class Product
    {
        public string ProductName { get; set; }
    }

    public partial class HowToHowtoUseExpressionDescriptors : Window
    {
        public class Employee
        {
            public List<Order> Orders { get; set; }
        }

        public HowToHowtoUseExpressionDescriptors()
        {
            this.InitializeComponent();

            // >> radgridview-how-to-howto-use-expression-descriptors-example_1_create_a_generic_sortdescriptor_t-cs
            var descriptor = new SortDescriptor<Employee, double>
            {
                SortingExpression = e => e.Orders.SelectMany(o => o.Details).Sum(d => d.UnitPrice * d.Quantity),
                SortDirection = ListSortDirection.Descending
            };
            // << radgridview-how-to-howto-use-expression-descriptors-example_1_create_a_generic_sortdescriptor_t-cs


           
        }

        public void DummyMethod1()
        {
            // >> radgridview-how-to-howto-use-expression-descriptors-example_2_create_a_generic_groupdescriptor_t-cs
            var descriptor = new GroupDescriptor<Employee, int, int>
            {
                GroupingExpression = e => e.Orders.Where(o => o.Details.Any(d => d.Product.ProductName.Contains("Syrup"))).Count(),
                SortDirection = ListSortDirection.Ascending
            };
            // << radgridview-how-to-howto-use-expression-descriptors-example_2_create_a_generic_groupdescriptor_t-cs
        }

        public void DummyMethod2()
        {
            var prospects = new List<Employee>();
            // >> radgridview-how-to-howto-use-expression-descriptors-example_3_create_a_generic_filterdescriptor_t-cs
            var descriptor = new FilterDescriptor<Employee> { FilteringExpression = e => prospects.Contains(e) };
            // << radgridview-how-to-howto-use-expression-descriptors-example_3_create_a_generic_filterdescriptor_t-cs
        }
    }
}