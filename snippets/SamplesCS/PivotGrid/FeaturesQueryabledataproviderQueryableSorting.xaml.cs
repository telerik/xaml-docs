using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Pivot.Queryable;
using Telerik.Pivot.Core;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class FeaturesQueryabledataproviderQueryableSorting : Window
    {
        public FeaturesQueryabledataproviderQueryableSorting()
        {
            this.InitializeComponent();
        }
        void Test1()
        {
            // >> radpivotgrid-features-queryabledataprovider-queryable-sorting-block_2-cs
            var shipCountryGroupDescription = new QueryablePropertyGroupDescription();
            shipCountryGroupDescription.PropertyName = "ShipCountry";
            shipCountryGroupDescription.SortOrder = Telerik.Pivot.Core.SortOrder.Ascending;

            var freightCountryGroupDescription = new QueryableDoubleGroupDescription();
            freightCountryGroupDescription.PropertyName = "ShipCountry";
            freightCountryGroupDescription.SortOrder = Telerik.Pivot.Core.SortOrder.Descending;

            var orderDateCountryGroupDescription = new QueryableDateTimeGroupDescription();
            orderDateCountryGroupDescription.PropertyName = "OrderDate";
            orderDateCountryGroupDescription.SortOrder = Telerik.Pivot.Core.SortOrder.Ascending;
            // << radpivotgrid-features-queryabledataprovider-queryable-sorting-block_2-cs
        }
        void Test2()
        {
            // >> radpivotgrid-features-queryabledataprovider-queryable-sorting-block_4-cs
            var shipCountryGroupDescription = new QueryablePropertyGroupDescription();
            shipCountryGroupDescription.PropertyName = "ShipCountry";
            shipCountryGroupDescription.SortOrder = Telerik.Pivot.Core.SortOrder.None;

            var freightCountryGroupDescription = new QueryableDoubleGroupDescription();
            freightCountryGroupDescription.PropertyName = "ShipCountry";
            freightCountryGroupDescription.SortOrder = Telerik.Pivot.Core.SortOrder.None;

            var orderDateCountryGroupDescription = new QueryableDateTimeGroupDescription();
            orderDateCountryGroupDescription.PropertyName = "OrderDate";
            orderDateCountryGroupDescription.SortOrder = Telerik.Pivot.Core.SortOrder.None;
            // << radpivotgrid-features-queryabledataprovider-queryable-sorting-block_4-cs
        }
        void Test3()
        {
            // >> radpivotgrid-features-queryabledataprovider-queryable-sorting-block_6-cs
            var shipCountryGroupDescription = new QueryablePropertyGroupDescription();
            shipCountryGroupDescription.PropertyName = "ShipCountry";
            shipCountryGroupDescription.SortOrder = Telerik.Pivot.Core.SortOrder.Ascending;
            shipCountryGroupDescription.GroupComparer = new GrandTotalComparer() { AggregateIndex = 0 };

            var freightCountryGroupDescription = new QueryableDoubleGroupDescription();
            freightCountryGroupDescription.PropertyName = "Freight";
            freightCountryGroupDescription.SortOrder = Telerik.Pivot.Core.SortOrder.Descending;
            freightCountryGroupDescription.GroupComparer = new GrandTotalComparer() { AggregateIndex = 1 };

            var orderDateCountryGroupDescription = new QueryableDateTimeGroupDescription();
            orderDateCountryGroupDescription.PropertyName = "OrderDate";
            orderDateCountryGroupDescription.SortOrder = Telerik.Pivot.Core.SortOrder.Ascending;
            orderDateCountryGroupDescription.GroupComparer = new GrandTotalComparer() { AggregateIndex = 0 };
            // << radpivotgrid-features-queryabledataprovider-queryable-sorting-block_6-cs
        }
    }
}