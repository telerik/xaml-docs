using System.Windows;
using Telerik.Pivot.Core;
using Telerik.Pivot.Core.Aggregates;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class FeaturesLocaldatasourceproviderAggregationFunctions : Window
    {
        public FeaturesLocaldatasourceproviderAggregationFunctions()
        {
            this.InitializeComponent();
            // >> radpivotgrid-features-localdatasourceprovider-aggregation-functions-block_2-cs
            PropertyAggregateDescription aggregate = new PropertyAggregateDescription();
            aggregate.PropertyName = "Price";
            aggregate.AggregateFunction = AggregateFunctions.StdDevP;
            // << radpivotgrid-features-localdatasourceprovider-aggregation-functions-block_2-cs
        }



    }
}