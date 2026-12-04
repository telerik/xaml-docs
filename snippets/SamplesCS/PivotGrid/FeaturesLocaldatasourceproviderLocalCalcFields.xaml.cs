using System.Collections.Generic;
using System.Windows;
using Telerik.Pivot.Core;
using Telerik.Pivot.Core.Aggregates;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.VirtualGrid;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class FeaturesLocaldatasourceproviderLocalCalcFields : Window
    {
        LocalDataSourceProvider dataProvider = new LocalDataSourceProvider();
        public FeaturesLocaldatasourceproviderLocalCalcFields()
        {
            this.InitializeComponent();
            // >> radpivotgrid-features-localdatasourceprovider-local-calc-fields-block_3-cs
            var calculatedField = new CommissionCalculatedField();
            calculatedField.Name = "Commission";
            dataProvider.CalculatedFields.Add(calculatedField);
            // << radpivotgrid-features-localdatasourceprovider-local-calc-fields-block_3-cs

            // >> radpivotgrid-features-localdatasourceprovider-local-calc-fields-block_5-cs
            var calculatedAggregate = new CalculatedAggregateDescription();
            calculatedAggregate.CalculatedFieldName = "Commission";
            dataProvider.AggregateDescriptions.Add(calculatedAggregate);
            // << radpivotgrid-features-localdatasourceprovider-local-calc-fields-block_5-cs
        }
    }
    // >> radpivotgrid-features-localdatasourceprovider-local-calc-fields-block_1-cs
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
    // << radpivotgrid-features-localdatasourceprovider-local-calc-fields-block_1-cs
}