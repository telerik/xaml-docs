using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Pivot.Core.Filtering;
using Telerik.Pivot.Core;
using Telerik.Pivot.Core.Aggregates;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class PopulatingWithDataDataLocaldatasource : Window
    {
        public PopulatingWithDataDataLocaldatasource()
        {
            this.InitializeComponent();
        }
        void Test1()
        {
            // >> radpivotgrid-populating-with-data-data-localdatasource-block_2-cs
            LocalDataSourceProvider localDataProvider = new LocalDataSourceProvider();
            this.radPivotGrid1.DataProvider = localDataProvider;
            this.radPivotFieldList1.DataProvider = localDataProvider;
            // << radpivotgrid-populating-with-data-data-localdatasource-block_2-cs
        }

        void Test2()
        {

            ObservableCollection<string> MyCollection = new ObservableCollection<string>();

            // >> radpivotgrid-populating-with-data-data-localdatasource-block_3-cs
            LocalDataSourceProvider localDataProvider = new LocalDataSourceProvider();
            localDataProvider.ItemsSource = MyCollection;
            this.radPivotGrid1.DataProvider = localDataProvider;
            this.radPivotFieldList1.DataProvider = localDataProvider;
            // << radpivotgrid-populating-with-data-data-localdatasource-block_3-cs
        }
        void Test3()
        {
            LocalDataSourceProvider localDataProvider = new LocalDataSourceProvider();

            // >> radpivotgrid-populating-with-data-data-localdatasource-block_5-cs
            Telerik.Pivot.Core.PropertyGroupDescription propertyGroupDescription = new Telerik.Pivot.Core.PropertyGroupDescription();
            propertyGroupDescription.PropertyName = "Name";
            DateTimeGroupDescription dateTimeGroupDescription = new DateTimeGroupDescription();
            dateTimeGroupDescription.PropertyName = "Date";
            dateTimeGroupDescription.Step = DateTimeStep.Month;

            using (localDataProvider.DeferRefresh())
            {
                localDataProvider.RowGroupDescriptions.Add(propertyGroupDescription);
                localDataProvider.RowGroupDescriptions.Add(dateTimeGroupDescription);
            }
            ;
            // << radpivotgrid-populating-with-data-data-localdatasource-block_5-cs
        }
        void Test4()
        {
            LocalDataSourceProvider localDataProvider = new LocalDataSourceProvider();

            // >> radpivotgrid-populating-with-data-data-localdatasource-block_7-cs
            DoubleGroupDescription doubleGroupDescription = new DoubleGroupDescription();
            doubleGroupDescription.PropertyName = "Price";
            localDataProvider.ColumnGroupDescriptions.Add(doubleGroupDescription);
            // << radpivotgrid-populating-with-data-data-localdatasource-block_7-cs
        }
        void Test5()
        {
            LocalDataSourceProvider localDataProvider = new LocalDataSourceProvider();

            // >> radpivotgrid-populating-with-data-data-localdatasource-block_9-cs
            PropertyAggregateDescription propertyAggregateDescription1 = new PropertyAggregateDescription();
            propertyAggregateDescription1.PropertyName = "Price";
            propertyAggregateDescription1.StringFormat = "C";
            propertyAggregateDescription1.AggregateFunction = AggregateFunctions.Average;

            PropertyAggregateDescription propertyAggregateDescription2 = new PropertyAggregateDescription();
            propertyAggregateDescription2.PropertyName = "Quantity";

            using (localDataProvider.DeferRefresh())
            {
                localDataProvider.AggregateDescriptions.Add(propertyAggregateDescription1);
                localDataProvider.AggregateDescriptions.Add(propertyAggregateDescription2);
            }
            ;
            // << radpivotgrid-populating-with-data-data-localdatasource-block_9-cs
        }
        // >> radpivotgrid-populating-with-data-data-localdatasource-block_11-cs
        private void LocalDataSourceProvider_PrepareDescriptionForField(object sender, PrepareDescriptionForFieldEventArgs e)
        {
            var description = e.Description as PropertyAggregateDescription;
            if (description != null)
            {
                description.IgnoreNullValues = true;
            }
        }
        // << radpivotgrid-populating-with-data-data-localdatasource-block_11-cs
        void Test6()
        {
            LocalDataSourceProvider localDataProvider = new LocalDataSourceProvider();
            // >> radpivotgrid-populating-with-data-data-localdatasource-block_13-cs
            TextCondition txtCondition = new TextCondition();
            txtCondition.Comparison = TextComparison.BeginsWith;
            txtCondition.Pattern = "N";

            PropertyFilterDescription filterDescription = new PropertyFilterDescription();
            filterDescription.PropertyName = "Name";
            filterDescription.Condition = txtCondition;
            localDataProvider.FilterDescriptions.Add(filterDescription);
            // << radpivotgrid-populating-with-data-data-localdatasource-block_13-cs
        }
    }
}