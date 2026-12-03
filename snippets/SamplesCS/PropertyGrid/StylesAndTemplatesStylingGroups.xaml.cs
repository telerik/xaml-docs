using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.PropertyGrid
{
    public partial class StylesAndTemplatesStylingGroups : Window
    {
        public StylesAndTemplatesStylingGroups()
        {
            this.InitializeComponent();
            // >> radpropertygrid-styles-and-templates-styling-groups-block_3-cs
            Employee employee = new Employee()
            {
                FirstName = "Nancy",
                LastName = "Porter",
                Title = "Sales Representative",
                HomePhone = "0088 888 3433"
            };
            PropertyGrid.Item = employee;
            // << radpropertygrid-styles-and-templates-styling-groups-block_3-cs
        }

        // >> radpropertygrid-styles-and-templates-styling-groups-block_1-cs
        public class Employee
        {
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Title { get; set; }
            public string HomePhone { get; set; }
        }
        // << radpropertygrid-styles-and-templates-styling-groups-block_1-cs



    }
}