using System.Windows;
using Telerik.Pivot.Core;
using Telerik.Pivot.Core.Aggregates;
using Telerik.Pivot.Core.Totals;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class FeaturesLocaldatasourceproviderCalculations : Window
    {
        public FeaturesLocaldatasourceproviderCalculations()
        {
            this.InitializeComponent();
        }

        private void DifferenceFromExample()
        {
            // >> radpivotgrid-features-localdatasourceprovider-calculations-block_2-cs
            PropertyAggregateDescription aggregate = new PropertyAggregateDescription();
            aggregate.AggregateFunction = AggregateFunctions.Sum;
            aggregate.PropertyName = "Price";
            aggregate.TotalFormat = new DifferenceFrom() { Axis = PivotAxis.Rows, Level = 0, GroupName = "Pen" };
            // << radpivotgrid-features-localdatasourceprovider-calculations-block_2-cs
        }

        private void DifferenceFromNextExample()
        {
            // >> radpivotgrid-features-localdatasourceprovider-calculations-block_4-cs
            PropertyAggregateDescription aggregate = new PropertyAggregateDescription();
            aggregate.AggregateFunction = AggregateFunctions.Sum;
            aggregate.PropertyName = "Price";
            aggregate.TotalFormat = new DifferenceFromNext() { Axis = PivotAxis.Rows, Level = 0 };
            // << radpivotgrid-features-localdatasourceprovider-calculations-block_4-cs
        }

        private void PercentDifferenceFromExample()
        {
            // >> radpivotgrid-features-localdatasourceprovider-calculations-block_6-cs
            PropertyAggregateDescription aggregate = new PropertyAggregateDescription();
            aggregate.AggregateFunction = AggregateFunctions.Sum;
            aggregate.PropertyName = "Price";
            aggregate.TotalFormat = new PercentDifferenceFrom() { Axis = PivotAxis.Rows, Level = 0, GroupName = "Pen" };
            // << radpivotgrid-features-localdatasourceprovider-calculations-block_6-cs
        }

        private void IndexExample()
        {
            // >> radpivotgrid-features-localdatasourceprovider-calculations-block_8-cs
            PropertyAggregateDescription aggregate = new PropertyAggregateDescription();
            aggregate.AggregateFunction = AggregateFunctions.Sum;
            aggregate.PropertyName = "Price";
            aggregate.TotalFormat = new Index();
            // << radpivotgrid-features-localdatasourceprovider-calculations-block_8-cs
        }

        private void RunningTotalsInExample()
        {
            // >> radpivotgrid-features-localdatasourceprovider-calculations-block_10-cs
            PropertyAggregateDescription aggregate = new PropertyAggregateDescription();
            aggregate.AggregateFunction = AggregateFunctions.Sum;
            aggregate.PropertyName = "Price";
            aggregate.TotalFormat = new RunningTotalsIn() { Axis = PivotAxis.Rows, Level = 0 };
            // << radpivotgrid-features-localdatasourceprovider-calculations-block_10-cs
        }

        private void PercentRunningTotalsInExample()
        {
            // >> radpivotgrid-features-localdatasourceprovider-calculations-block_12-cs
            PropertyAggregateDescription aggregate = new PropertyAggregateDescription();
            aggregate.AggregateFunction = AggregateFunctions.Sum;
            aggregate.PropertyName = "Price";
            aggregate.TotalFormat = new PercentRunningTotalsIn() { Axis = PivotAxis.Rows, Level = 0 };
            // << radpivotgrid-features-localdatasourceprovider-calculations-block_12-cs
        }

        private void RankTotalsExample()
        {
            // >> radpivotgrid-features-localdatasourceprovider-calculations-block_14-cs
            PropertyAggregateDescription aggregate = new PropertyAggregateDescription();
            aggregate.AggregateFunction = AggregateFunctions.Sum;
            aggregate.PropertyName = "Price";
            aggregate.TotalFormat = new RankTotals() { Axis = PivotAxis.Rows, Level = 0 };
            // << radpivotgrid-features-localdatasourceprovider-calculations-block_14-cs
        }

        private void DifferenceFromExample2()
        {
            // >> radpivotgrid-features-localdatasourceprovider-calculations-block_16-cs
            PropertyAggregateDescription aggregate = new PropertyAggregateDescription();
            aggregate.AggregateFunction = AggregateFunctions.Sum;
            aggregate.PropertyName = "Price";
            aggregate.TotalFormat = new DifferenceFrom() { Axis = PivotAxis.Rows, Level = 0, GroupName = "Pen" };
            // << radpivotgrid-features-localdatasourceprovider-calculations-block_16-cs
        }



    }
}