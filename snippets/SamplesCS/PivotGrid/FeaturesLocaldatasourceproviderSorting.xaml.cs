using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Pivot.Core;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class FeaturesLocaldatasourceproviderSorting : Window
    {
        public FeaturesLocaldatasourceproviderSorting()
        {
            this.InitializeComponent();
        }

        private void SortOrderExample()
        {
            // >> radpivotgrid-features-localdatasourceprovider-sorting-block_2-cs
            Telerik.Pivot.Core.PropertyGroupDescription propGroupDescription = new Telerik.Pivot.Core.PropertyGroupDescription();
            propGroupDescription.PropertyName = "Name";
            propGroupDescription.SortOrder = SortOrder.Descending;

            DoubleGroupDescription doubleGroupDescription = new DoubleGroupDescription();
            doubleGroupDescription.PropertyName = "Price";
            doubleGroupDescription.SortOrder = SortOrder.Ascending;

            DateTimeGroupDescription dateTimeGroupDescription = new DateTimeGroupDescription();
            dateTimeGroupDescription.PropertyName = "Date";
            dateTimeGroupDescription.SortOrder = SortOrder.Descending;
            // << radpivotgrid-features-localdatasourceprovider-sorting-block_2-cs
        }

        private void SortOrderNoneExample()
        {
            // >> radpivotgrid-features-localdatasourceprovider-sorting-block_4-cs
            Telerik.Pivot.Core.PropertyGroupDescription propGroupDescription = new Telerik.Pivot.Core.PropertyGroupDescription();
            propGroupDescription.PropertyName = "Name";
            propGroupDescription.SortOrder = SortOrder.None;

            DoubleGroupDescription doubleGroupDescription = new DoubleGroupDescription();
            doubleGroupDescription.PropertyName = "Price";
            doubleGroupDescription.SortOrder = SortOrder.None;

            DateTimeGroupDescription dateTimeGroupDescription = new DateTimeGroupDescription();
            dateTimeGroupDescription.PropertyName = "Date";
            dateTimeGroupDescription.SortOrder = SortOrder.None;
            // << radpivotgrid-features-localdatasourceprovider-sorting-block_4-cs
        }

        private void GrandTotalComparerExample()
        {
            // >> radpivotgrid-features-localdatasourceprovider-sorting-block_6-cs
            Telerik.Pivot.Core.PropertyGroupDescription propGroupDescription = new Telerik.Pivot.Core.PropertyGroupDescription();
            propGroupDescription.PropertyName = "Name";
            propGroupDescription.SortOrder = SortOrder.Descending;
            propGroupDescription.GroupComparer = new GrandTotalComparer() { AggregateIndex = 0 };

            DoubleGroupDescription doubleGroupDescription = new DoubleGroupDescription();
            doubleGroupDescription.PropertyName = "Price";
            doubleGroupDescription.SortOrder = SortOrder.Ascending;
            doubleGroupDescription.GroupComparer = new GrandTotalComparer() { AggregateIndex = 1 };

            DateTimeGroupDescription dateTimeGroupDescription = new DateTimeGroupDescription();
            dateTimeGroupDescription.PropertyName = "Date";
            dateTimeGroupDescription.SortOrder = SortOrder.Descending;
            dateTimeGroupDescription.GroupComparer = new GrandTotalComparer() { AggregateIndex = 0 };
            // << radpivotgrid-features-localdatasourceprovider-sorting-block_6-cs
        }

    }
}
