using System.Linq;
using System.Windows;
using Telerik.Pivot.Core;
using Telerik.Pivot.Core.Fields;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class FeaturesLocaldatasourceproviderDatetimegroupdescription : Window
    {
        public FeaturesLocaldatasourceproviderDatetimegroupdescription()
        {
            this.InitializeComponent();
        }

        private void DateTimeGroupDescriptionExample()
        {
            // >> radpivotgrid-features-localdatasourceprovider-datetimegroupdescription-block_2-cs
            DateTimeGroupDescription dateTimeGroupDescription1 = new DateTimeGroupDescription();
            dateTimeGroupDescription1.PropertyName = "Date";
            dateTimeGroupDescription1.Step = DateTimeStep.Quarter;
            DateTimeGroupDescription dateTimeGroupDescription2 = new DateTimeGroupDescription();
            dateTimeGroupDescription2.PropertyName = "Date";
            dateTimeGroupDescription2.Step = DateTimeStep.Month;
            Telerik.Pivot.Core.PropertyGroupDescription propertyGroupDescription = new Telerik.Pivot.Core.PropertyGroupDescription();
            propertyGroupDescription.PropertyName = "Date";

            var dataProvider = new LocalDataSourceProvider();
            dataProvider.RowGroupDescriptions.Add(dateTimeGroupDescription1);
            dataProvider.RowGroupDescriptions.Add(dateTimeGroupDescription2);
            dataProvider.RowGroupDescriptions.Add(propertyGroupDescription);
            // << radpivotgrid-features-localdatasourceprovider-datetimegroupdescription-block_2-cs
        }

        private void FieldDescriptionsProviderExample()
        {
            // >> radpivotgrid-features-localdatasourceprovider-datetimegroupdescription-block_4-cs
            var dataProvider = new LocalDataSourceProvider();
            dataProvider.ItemsSource = new Source();
            var descriptionProvider = new LocalDataSourceFieldDescriptionsProvider();
            descriptionProvider.AddingContainerNode += LocalDataSourceFieldDescriptionsProvider_ContainerNodeAdded;
            dataProvider.FieldDescriptionsProvider = descriptionProvider;
            // << radpivotgrid-features-localdatasourceprovider-datetimegroupdescription-block_4-cs
        }



        // >> radpivotgrid-features-localdatasourceprovider-datetimegroupdescription-block_5-cs
        void LocalDataSourceFieldDescriptionsProvider_ContainerNodeAdded(object sender, ContainerNodeEventArgs e)
        {
            //Use the name of the DateTime property, in our case it is Date
            if (e.ContainerNode.Name == "Date")
            {
                foreach (var containerNode in e.ContainerNode.Children)
                {
                    FieldInfoNode fin = containerNode as FieldInfoNode;
                    if (containerNode.Name == "Date.Hour")
                    {
                        //Show Hour from the DateTime tree
                        (fin.FieldInfo as PropertyFieldInfo).AutoGenerateField = true;
                    }
                }
            }
        }
        // << radpivotgrid-features-localdatasourceprovider-datetimegroupdescription-block_5-cs

        // >> radpivotgrid-features-localdatasourceprovider-datetimegroupdescription-block_6-cs
        void LocalDataSourceFieldDescriptionsProvider_ContainerNodeAdded2(object sender, ContainerNodeEventArgs e)
        {
            //Use the name of the DateTime property, in our case it is Date
            if (e.ContainerNode.Name == "Date")
            {
                foreach (var containerNode in e.ContainerNode.Children)
                {
                    FieldInfoNode fin = containerNode as FieldInfoNode;
                    if (containerNode.Name == "Date.Year")
                    {
                        //Remove Year from the DateTime tree
                        (fin.FieldInfo as PropertyFieldInfo).AutoGenerateField = false;
                    }
                }
            }
        }
        // << radpivotgrid-features-localdatasourceprovider-datetimegroupdescription-block_6-cs

        // >> radpivotgrid-features-localdatasourceprovider-datetimegroupdescription-block_7-cs
        void LocalDataSourceFieldDescriptionsProvider_ContainerNodeAdded3(object sender, ContainerNodeEventArgs e)
        {
            //Use the name of the DateTime property, in our case it is Date
            if (e.ContainerNode.Name == "Date")
            {
                e.Cancel = true;
            }
        }
        // << radpivotgrid-features-localdatasourceprovider-datetimegroupdescription-block_7-cs

        // >> radpivotgrid-features-localdatasourceprovider-datetimegroupdescription-block_8-cs
        void LocalDataSourceFieldDescriptionsProvider_ContainerNodeAdded4(object sender, ContainerNodeEventArgs e)
        {
            //Use the name of the DateTime property, in our case it is Date
            if (e.ContainerNode.Name == "Date")
            {
                //Find the children Date.Month and show it.
                FieldInfoNode fin = e.ContainerNode.Children.First<ContainerNode>(cn => cn.Name == "Date.Month") as FieldInfoNode;
                e.ContainerNode = fin;
            }
        }

        // << radpivotgrid-features-localdatasourceprovider-datetimegroupdescription-block_8-cs
        private class Source
        {
            public Source()
            {
            }
        }

        private void LocalDataSourceFieldDescriptionsProvider_ContainerNodeAdded_1(object sender, ContainerNodeEventArgs e)
        {

        }
    }

}