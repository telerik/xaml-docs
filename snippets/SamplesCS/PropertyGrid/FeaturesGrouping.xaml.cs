using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.PropertyGrid
{
    public partial class FeaturesGrouping : Window
    {
        public FeaturesGrouping()
        {
            this.InitializeComponent();
            // >> radpropertygrid-features-grouping-block_2-cs
            Employee employee = new Employee()
            {
                FirstName = "Nancy",
                LastName = "Davolio",
                Title = "Sales Representative",
                HomePhone = "(206) 555-9857"
            };
            this.PropertyGrid1.Item = employee;
            // << radpropertygrid-features-grouping-block_2-cs

            // >> radpropertygrid-features-grouping-block_3-cs
            this.PropertyGrid1.ExpandGroup("Group Name");
            // << radpropertygrid-features-grouping-block_3-cs

            // >> radpropertygrid-features-grouping-block_4-cs
            this.PropertyGrid1.CollapseGroup("Group Name");
            // << radpropertygrid-features-grouping-block_4-cs

            // >> radpropertygrid-features-grouping-block_5-cs
            this.PropertyGrid1.ExpandAllGroups();
            // << radpropertygrid-features-grouping-block_5-cs

            // >> radpropertygrid-features-grouping-block_6-cs
            this.PropertyGrid1.CollapseAllGroups();
            // << radpropertygrid-features-grouping-block_6-cs

            // >> radpropertygrid-features-grouping-block_7-cs
            this.PropertyGrid1.GroupDefinitions.SuspendNotifications();
            // Execute additional logic
            this.PropertyGrid1.GroupDefinitions.ResumeNotifications();
            // << radpropertygrid-features-grouping-block_7-cs

            // >> radpropertygrid-features-grouping-block_8-cs
            this.PropertyGrid1.AutoExpandGroups = false;
            // << radpropertygrid-features-grouping-block_8-cs
        }

        private class Employee
        {
            public Employee()
            {
            }

            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Title { get; set; }
            public string HomePhone { get; set; }
        }
    }
}