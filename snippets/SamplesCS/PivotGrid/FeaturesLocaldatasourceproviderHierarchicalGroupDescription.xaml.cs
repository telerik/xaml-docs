using Telerik.Windows.Controls;
using System.Windows;
using System;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class FeaturesLocaldatasourceproviderHierarchicalGroupDescription : Window
    {
        public FeaturesLocaldatasourceproviderHierarchicalGroupDescription()
        {
            this.InitializeComponent();
        }

        // >> radpivotgrid-features-localdatasourceprovider-hierarchical-group-description-block_1-cs
        public class Order
        {
            public Customer Customer { get; set; }
            public string Product { get; set; }
            public int Quantity { get; set; }
            public string Promotion { get; set; }
            public DateTime Date { get; set; }
        }

        public class Customer
        {
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public Company Company { get; set; }
        }

        public class Company
        {
            public string Name { get; set; }
            public string Industry { get; set; }
        }
        // << radpivotgrid-features-localdatasourceprovider-hierarchical-group-description-block_1-cs

    }
}