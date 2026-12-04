using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Pivot.Queryable;
using Telerik.Pivot.Queryable.Filtering;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class PopulatingWithDataDataQueryable : Window
    {
        public IQueryable MyCollection { get; private set; }

        public PopulatingWithDataDataQueryable()
        {
            this.InitializeComponent();
        }
        RadPivotFieldList radPivotFieldList1 = new RadPivotFieldList();
        RadPivotGrid radPivotGrid1 = new RadPivotGrid();
        void Test1()
        {

            // >> radpivotgrid-populating-with-data-data-queryable-block_2-cs
            QueryableDataProvider queryableDataProvider = new QueryableDataProvider();
            this.radPivotGrid1.DataProvider = queryableDataProvider;
            this.radPivotFieldList1.DataProvider = queryableDataProvider;
            // << radpivotgrid-populating-with-data-data-queryable-block_2-cs
        }
        void Test2()
        {

            // >> radpivotgrid-populating-with-data-data-queryable-block_3-cs
            QueryableDataProvider queryableDataProvider = new QueryableDataProvider();
            queryableDataProvider.Source = MyCollection;
            this.radPivotGrid1.DataProvider = queryableDataProvider;
            this.radPivotFieldList1.DataProvider = queryableDataProvider;
            // << radpivotgrid-populating-with-data-data-queryable-block_3-cs
        }
        void Test3()
        {
            QueryableDataProvider queryableDataProvider = new QueryableDataProvider();

            // >> radpivotgrid-populating-with-data-data-queryable-block_5-cs
            var shipCountryGroupDescription = new QueryablePropertyGroupDescription();
            shipCountryGroupDescription.PropertyName = "ShipCountry";

            var freightCountryGroupDescription = new QueryableDoubleGroupDescription();
            freightCountryGroupDescription.PropertyName = "Freight"; ;

            var orderDateCountryGroupDescription = new QueryableDateTimeGroupDescription();
            orderDateCountryGroupDescription.PropertyName = "OrderDate";

            using (queryableDataProvider.DeferRefresh())
            {
                queryableDataProvider.RowGroupDescriptions.Add(shipCountryGroupDescription);
                queryableDataProvider.RowGroupDescriptions.Add(freightCountryGroupDescription);
                queryableDataProvider.RowGroupDescriptions.Add(orderDateCountryGroupDescription);
            }
            // << radpivotgrid-populating-with-data-data-queryable-block_5-cs
        }
        void Test4()
        {
            QueryableDataProvider queryableDataProvider = new QueryableDataProvider();

            // >> radpivotgrid-populating-with-data-data-queryable-block_7-cs
            QueryableDoubleGroupDescription doubleGroupDescription = new QueryableDoubleGroupDescription();
            doubleGroupDescription.PropertyName = "Freight";
            queryableDataProvider.ColumnGroupDescriptions.Add(doubleGroupDescription);
            // << radpivotgrid-populating-with-data-data-queryable-block_7-cs
        }
        void Test5()
        {
            QueryableDataProvider queryableDataProvider = new QueryableDataProvider();

            // >> radpivotgrid-populating-with-data-data-queryable-block_9-cs
            var freightAggregateDescription = new QueryablePropertyAggregateDescription();
            freightAggregateDescription.PropertyName = "Freight";
            freightAggregateDescription.StringFormat = "C";
            freightAggregateDescription.AggregateFunction = QueryableAggregateFunction.Max;

            var shipViaAggregateDescription = new QueryablePropertyAggregateDescription();
            freightAggregateDescription.PropertyName = "ShipVia";


            using (queryableDataProvider.DeferRefresh())
            {
                queryableDataProvider.AggregateDescriptions.Add(freightAggregateDescription);
                queryableDataProvider.AggregateDescriptions.Add(shipViaAggregateDescription);
            }
            ;
            // << radpivotgrid-populating-with-data-data-queryable-block_9-cs
        }


        // >> radpivotgrid-populating-with-data-data-queryable-block_11-cs
        private void QueryableDataProvider_PrepareDescriptionForField(object sender, Telerik.Pivot.Core.PrepareDescriptionForFieldEventArgs e)
        {
            var description = e.Description as QueryablePropertyAggregateDescription;
            if (description != null)
            {
                description.IgnoreNullValues = true;
            }
        }
        // << radpivotgrid-populating-with-data-data-queryable-block_11-cs

        void Test6()
        {
            QueryableDataProvider queryableDataProvider = new QueryableDataProvider();
            // >> radpivotgrid-populating-with-data-data-queryable-block_13-cs
            var freightFilterDescription = new QueryablePropertyFilterDescription();
            freightFilterDescription.PropertyName = "Freight";
            var intervalCondition = new QueryableIntervalCondition();
            intervalCondition.From = 10;
            intervalCondition.To = 200;
            freightFilterDescription.Condition = intervalCondition;

            queryableDataProvider.FilterDescriptions.Add(freightFilterDescription);
            // << radpivotgrid-populating-with-data-data-queryable-block_13-cs
        }
    }
}