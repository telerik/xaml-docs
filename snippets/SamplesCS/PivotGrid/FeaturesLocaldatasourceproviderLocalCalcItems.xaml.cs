using System.Linq;
using System.Windows;
using Telerik.Pivot.Core;
using Telerik.Pivot.Core.Aggregates;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.VirtualGrid;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class FeaturesLocaldatasourceproviderLocalCalcItems : Window
    {
        LocalDataSourceProvider dataProvider = new LocalDataSourceProvider();
        public FeaturesLocaldatasourceproviderLocalCalcItems()
        {
            this.InitializeComponent();
            // >> radpivotgrid-features-localdatasourceprovider-local-calc-items-block_3-cs
            var propertyGroupDescription = new Telerik.Pivot.Core.PropertyGroupDescription();
            propertyGroupDescription.PropertyName = "Salesperson";
            var calculatedItem = new MenAverageSales();
            calculatedItem.GroupName = "Average Sales (Men)";
            propertyGroupDescription.CalculatedItems.Add(calculatedItem);
            dataProvider.ColumnGroupDescriptions.Add(propertyGroupDescription);
            // << radpivotgrid-features-localdatasourceprovider-local-calc-items-block_3-cs

            // >> radpivotgrid-features-localdatasourceprovider-local-calc-items-block_6-cs
            var salesPersonGroupDescription = new Telerik.Pivot.Core.PropertyGroupDescription();
            salesPersonGroupDescription.PropertyName = "Salesperson";
            var menAvgSalesCalculatedItem = new MenAverageSales();
            menAvgSalesCalculatedItem.GroupName = "Average Sales (Men)";
            menAvgSalesCalculatedItem.SolveOrder = 1;
            salesPersonGroupDescription.CalculatedItems.Add(menAvgSalesCalculatedItem);

            var countryGroupDescription = new Telerik.Pivot.Core.PropertyGroupDescription();
            countryGroupDescription.PropertyName = "Country";
            var caCalculatedItem = new CA();
            caCalculatedItem.GroupName = "CA";
            caCalculatedItem.SolveOrder = 2;
            countryGroupDescription.CalculatedItems.Add(caCalculatedItem);

            dataProvider.ColumnGroupDescriptions.Add(salesPersonGroupDescription);
            dataProvider.RowGroupDescriptions.Add(countryGroupDescription);
            // << radpivotgrid-features-localdatasourceprovider-local-calc-items-block_6-cs
        }

        // >> radpivotgrid-features-localdatasourceprovider-local-calc-items-block_1-cs
        public class MenAverageSales : CalculatedItem
        {
            protected override AggregateValue GetValue(IAggregateSummaryValues aggregateSummaryValues)
            {
                AggregateValue[] aggregateValues = {
                aggregateSummaryValues.GetAggregateValue("Andrew Fuller"),
                aggregateSummaryValues.GetAggregateValue("Michael Suyama"),
                aggregateSummaryValues.GetAggregateValue("Robert King"),
                aggregateSummaryValues.GetAggregateValue("Steven Buchanan")
            };

                if (aggregateValues.ContainsError())
                {
                    return AggregateValue.ErrorAggregateValue;
                }

                double average = aggregateValues.Average(av => av.ConvertOrDefault<double>());
                return new DoubleAggregateValue(average);
            }
        }
        // << radpivotgrid-features-localdatasourceprovider-local-calc-items-block_1-cs



        // >> radpivotgrid-features-localdatasourceprovider-local-calc-items-block_4-cs
        private void LocalDataSourceProvider_PrepareDescriptionForField(object sender, PrepareDescriptionForFieldEventArgs e)
        {
            if (e.DescriptionType == DataProviderDescriptionType.Group && e.FieldInfo.DisplayName == "Salesperson")
            {
                var description = e.Description as Telerik.Pivot.Core.PropertyGroupDescription;

                if (description != null)
                {
                    var calculatedItem = new MenAverageSales();
                    calculatedItem.GroupName = "Average Sales (Men)";
                    description.CalculatedItems.Add(calculatedItem);
                }
            }
        }
        // << radpivotgrid-features-localdatasourceprovider-local-calc-items-block_4-cs

        private class CA : CalculatedItem
        {
            protected override AggregateValue GetValue(IAggregateSummaryValues aggregateSummaryValues)
            {
                throw new System.NotImplementedException();
            }
        }

    }
}