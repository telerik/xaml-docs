using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesResources : Window
    {
        public FeaturesResources()
        {
            this.InitializeComponent();
        }

        private RadScheduleView scheduleView = new RadScheduleView();

        private void ConfigureResources()
        {
            // >> radscheduleview-features-resources-block_7-cs
            ResourceType locationResource = new ResourceType("Location");
            locationResource.Resources.Add(new Resource("Room 1"));
            locationResource.Resources.Add(new Resource("Room 2"));
            locationResource.Resources.Add(new Resource("Room 3"));

            this.scheduleView.ResourceTypesSource = new ResourceTypeCollection
    {
        locationResource
    };

            GroupDescriptionCollection groupDescription = new GroupDescriptionCollection
    {
        new DateGroupDescription(),
        new ResourceGroupDescription{ ResourceType = "Location" }
    };

            this.scheduleView.GroupDescriptionsSource = groupDescription;
            // << radscheduleview-features-resources-block_7-cs
        }

    }
}