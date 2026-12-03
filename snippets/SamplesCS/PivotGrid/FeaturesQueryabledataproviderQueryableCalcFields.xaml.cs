using System.Collections.Generic;
using System.Windows;
using Telerik.Pivot.Core;
using Telerik.Pivot.Core.Aggregates;
using Telerik.Pivot.Queryable;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class FeaturesQueryabledataproviderQueryableCalcFields : Window
    {
        QueryableDataProvider dataProvider = new QueryableDataProvider();
        public FeaturesQueryabledataproviderQueryableCalcFields()
        {
            this.InitializeComponent();

            // >> radpivotgrid-features-queryabledataprovider-queryable-calc-fields-block_3-cs
            var queryableCalculatedField = new CommissionCalculatedField();
            queryableCalculatedField.Name = "Commission";
            dataProvider.CalculatedFields.Add(queryableCalculatedField);
            // << radpivotgrid-features-queryabledataprovider-queryable-calc-fields-block_3-cs

            // >> radpivotgrid-features-queryabledataprovider-queryable-calc-fields-block_5-cs
            var queryableCalculatedAggregate = new QueryableCalculatedAggregateDescription();
            queryableCalculatedAggregate.CalculatedFieldName = "Commission";
            dataProvider.AggregateDescriptions.Add(queryableCalculatedAggregate);
            // << radpivotgrid-features-queryabledataprovider-queryable-calc-fields-block_5-cs
        }

        // >> radpivotgrid-features-queryabledataprovider-queryable-calc-fields-block_1-cs
        public class CommissionCalculatedField : CalculatedField
        {
            private RequiredField extendPriceField;

            public CommissionCalculatedField()
            {
                this.Name = "Commission";
                this.extendPriceField = RequiredField.ForProperty("ExtendedPrice");
            }

            protected override IEnumerable<RequiredField> RequiredFields()
            {
                yield return this.extendPriceField;
            }

            protected override AggregateValue CalculateValue(IAggregateValues aggregateValues)
            {
                var aggregateValue = aggregateValues.GetAggregateValue(this.extendPriceField);
                if (aggregateValue.IsError())
                {
                    return aggregateValue;
                }

                double extendedPrice = aggregateValue.ConvertOrDefault<double>();
                if (extendedPrice > 15000)
                {
                    return new DoubleAggregateValue(extendedPrice * 0.1);
                }

                return null;
            }
        }
        // << radpivotgrid-features-queryabledataprovider-queryable-calc-fields-block_1-cs


    }
}