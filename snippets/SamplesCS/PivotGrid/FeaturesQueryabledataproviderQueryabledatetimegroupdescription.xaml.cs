using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Telerik.Pivot.Core;
using Telerik.Pivot.Core.Fields;
using Telerik.Pivot.Queryable;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class FeaturesQueryabledataproviderQueryabledatetimegroupdescription : Window
    {
        RadPivotGrid PivotGrid = new RadPivotGrid();
        public FeaturesQueryabledataproviderQueryabledatetimegroupdescription()
        {
            this.InitializeComponent();



            // >> radpivotgrid-features-queryabledataprovider-queryabledatetimegroupdescription-block_8-cs
            (this.PivotGrid.DataProvider as QueryableDataProvider).FieldDescriptionsProvider = new CustomQueryableFieldDescriptionsProvider();
            // << radpivotgrid-features-queryabledataprovider-queryabledatetimegroupdescription-block_8-cs

            // >> radpivotgrid-features-queryabledataprovider-queryabledatetimegroupdescription-block_2-cs
            QueryableDateTimeGroupDescription dateTimeGroupDescription1 = new QueryableDateTimeGroupDescription();
            dateTimeGroupDescription1.PropertyName = "Date";
            dateTimeGroupDescription1.Step = DateTimeStep.Quarter;
            QueryableDateTimeGroupDescription dateTimeGroupDescription2 = new QueryableDateTimeGroupDescription();
            dateTimeGroupDescription2.PropertyName = "Date";
            dateTimeGroupDescription2.Step = DateTimeStep.Month;
            QueryablePropertyGroupDescription propertyGroupDescription = new QueryablePropertyGroupDescription();
            propertyGroupDescription.PropertyName = "Date";

            var dataProvider = new QueryableDataProvider();
            dataProvider.RowGroupDescriptions.Add(dateTimeGroupDescription1);
            dataProvider.RowGroupDescriptions.Add(dateTimeGroupDescription2);
            dataProvider.RowGroupDescriptions.Add(propertyGroupDescription);
            // << radpivotgrid-features-queryabledataprovider-queryabledatetimegroupdescription-block_2-cs
            // >> radpivotgrid-features-queryabledataprovider-queryabledatetimegroupdescription-block_4-cs
            (this.PivotGrid.DataProvider as QueryableDataProvider).FieldDescriptionsProvider.GetDescriptionsDataAsyncCompleted += FieldDescriptionsProvider_GetDescriptionsDataAsyncCompleted;
            // << radpivotgrid-features-queryabledataprovider-queryabledatetimegroupdescription-block_4-cs
        }





        // >> radpivotgrid-features-queryabledataprovider-queryabledatetimegroupdescription-block_5-cs
        private void FieldDescriptionsProvider_GetDescriptionsDataAsyncCompleted(object sender, Telerik.Pivot.Core.Fields.GetDescriptionsDataCompletedEventArgs e)
        {
            // The code below assumes that there is a DateTime property called "Date"
            var dateTimeNodes = e.DescriptionsData.RootFieldInfo.Children.Where(n => n.Caption == "Date").FirstOrDefault().Children;

            foreach (var dateTimeNode in dateTimeNodes)
            {
                var fieldInfoNode = dateTimeNode as FieldInfoNode;

                if (fieldInfoNode.FieldInfo.DisplayName == "Date - Week")
                {
                    (fieldInfoNode.FieldInfo as PropertyFieldInfo).AutoGenerateField = true;
                }
                if (fieldInfoNode.FieldInfo.DisplayName == "Date - Hour")
                {
                    (fieldInfoNode.FieldInfo as PropertyFieldInfo).AutoGenerateField = true;
                }
                if (fieldInfoNode.FieldInfo.DisplayName == "Date - Minute")
                {
                    (fieldInfoNode.FieldInfo as PropertyFieldInfo).AutoGenerateField = true;
                }
                if (fieldInfoNode.FieldInfo.DisplayName == "Date - Second")
                {
                    (fieldInfoNode.FieldInfo as PropertyFieldInfo).AutoGenerateField = true;
                }
            }
        }
        // << radpivotgrid-features-queryabledataprovider-queryabledatetimegroupdescription-block_5-cs
    }
    // >> radpivotgrid-features-queryabledataprovider-queryabledatetimegroupdescription-block_6-cs
    public class CustomQueryableFieldDescriptionsProvider : QueryableFieldDescriptionsProvider
    {
        protected override ContainerNode GetFieldDescriptionHierarchy(IEnumerable<IPivotFieldInfo> fieldInfos)
        {
            var hierarchy = base.GetFieldDescriptionHierarchy(fieldInfos);
            // The code below assumes that there is a DateTime property called "Date"
            var dateTimeNodes = hierarchy.Children.Where(n => n.Caption == "Date").FirstOrDefault().Children;

            foreach (var dateTimeNode in dateTimeNodes)
            {
                var fieldInfoNode = dateTimeNode as FieldInfoNode;

                if (fieldInfoNode.FieldInfo.DisplayName == "Date - Week")
                {
                    (fieldInfoNode.FieldInfo as PropertyFieldInfo).AutoGenerateField = true;
                }
                if (fieldInfoNode.FieldInfo.DisplayName == "Date - Hour")
                {
                    (fieldInfoNode.FieldInfo as PropertyFieldInfo).AutoGenerateField = true;
                }
                if (fieldInfoNode.FieldInfo.DisplayName == "Date - Minute")
                {
                    (fieldInfoNode.FieldInfo as PropertyFieldInfo).AutoGenerateField = true;
                }
                if (fieldInfoNode.FieldInfo.DisplayName == "Date - Second")
                {
                    (fieldInfoNode.FieldInfo as PropertyFieldInfo).AutoGenerateField = true;
                }
            }

            return hierarchy;
        }
    }
    // << radpivotgrid-features-queryabledataprovider-queryabledatetimegroupdescription-block_6-cs
}