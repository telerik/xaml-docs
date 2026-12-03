using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Data;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class GroupingHowToGenericDescriptor : Window
    {
        public class Product
        {
            public string ProductName { get; set; }
        }

        public class OrderDetail
        {
            public Product Product { get; set; }
        }

        public class Order
        {
            public List<OrderDetail> Details { get; set; }
        }

        public class Employee
        {
            public List<Order> Orders { get; set; }
        }

        public GroupingHowToGenericDescriptor()
        {
            this.InitializeComponent();
            // >> radgridview-grouping-how-to-generic-descriptor-example_1_create_a_generic_groupdescriptor_t-cs
            var descriptor = new GroupDescriptor<Employee, int, int>
            {
                GroupingExpression = e => e.Orders.Where(o => o.Details.Any(d => d.Product.ProductName.Contains("Syrup"))).Count(),
                SortDirection = ListSortDirection.Ascending
            };
            // << radgridview-grouping-how-to-generic-descriptor-example_1_create_a_generic_groupdescriptor_t-cs
        }
    }
}