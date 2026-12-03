using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Pivot.Queryable;
using Telerik.Pivot.Core.Filtering;
using Telerik.Pivot.Core;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class FeaturesQueryabledataproviderQueryableGroupFiltering : Window
    {
        public FeaturesQueryabledataproviderQueryableGroupFiltering()
        {
            this.InitializeComponent();
        }
        void Test1()
        {
            // >> radpivotgrid-features-queryabledataprovider-queryable-group-filtering-block_2-cs
            var shipCountryGroupDescription = new QueryableDoubleGroupDescription();
            shipCountryGroupDescription.PropertyName = "ShipCountry";
            var labelGroupFilter = new LabelGroupFilter();
            var textCondition = new TextCondition();
            textCondition.Comparison = TextComparison.Contains;
            textCondition.Pattern = "C";
            labelGroupFilter.Condition = textCondition;
            shipCountryGroupDescription.GroupFilter = labelGroupFilter;
            // << radpivotgrid-features-queryabledataprovider-queryable-group-filtering-block_2-cs
        }
        void Test2()
        {
            // >> radpivotgrid-features-queryabledataprovider-queryable-group-filtering-block_4-cs
            var shipCountryGroupDescription = new QueryablePropertyGroupDescription();
            shipCountryGroupDescription.PropertyName = "ShipCountry";

            var textCondition = new TextCondition();
            textCondition.Comparison = TextComparison.Contains;
            textCondition.Pattern = "n";

            var distinctCondition = new SetCondition();
            distinctCondition.Comparison = SetComparison.Includes;
            distinctCondition.Items.Add("Brazil");
            distinctCondition.Items.Add("Canada");
            distinctCondition.Items.Add("Denmark");

            var itemsFilterCondition = new ItemsFilterCondition();
            itemsFilterCondition.Condition = textCondition;
            itemsFilterCondition.DistinctCondition = distinctCondition;

            var labelGroupFilter = new LabelGroupFilter();
            labelGroupFilter.Condition = itemsFilterCondition;
            shipCountryGroupDescription.GroupFilter = labelGroupFilter;
            // << radpivotgrid-features-queryabledataprovider-queryable-group-filtering-block_4-cs
        }
        void Test3()
        {
            // >> radpivotgrid-features-queryabledataprovider-queryable-group-filtering-block_6-cs
            var shipCountryGroupDescription = new QueryablePropertyGroupDescription();
            shipCountryGroupDescription.PropertyName = "ShipCountry";
            var intervalCondition = new IntervalCondition();
            intervalCondition.Condition = IntervalComparison.IsBetween;
            intervalCondition.From = 50;
            intervalCondition.To = 70;

            var valueGroupFilter = new ValueGroupFilter();
            valueGroupFilter.AggregateIndex = 0;
            valueGroupFilter.Condition = intervalCondition;
            shipCountryGroupDescription.GroupFilter = valueGroupFilter;
            // << radpivotgrid-features-queryabledataprovider-queryable-group-filtering-block_6-cs
        }
        void Test4()
        {
            // >> radpivotgrid-features-queryabledataprovider-queryable-group-filtering-block_8-cs
            var shipCountryGroupDescription = new QueryablePropertyGroupDescription();
            shipCountryGroupDescription.PropertyName = "ShipCountry";
            var countFilter = new GroupsCountFilter();
            countFilter.AggregateIndex = 0;
            countFilter.Count = 4;
            countFilter.Selection = SortedListSelection.Top;
            shipCountryGroupDescription.GroupFilter = countFilter;
            // << radpivotgrid-features-queryabledataprovider-queryable-group-filtering-block_8-cs
        }
    }
}