using System;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.PropertyGrid
{
    public partial class GettingStartedGettingStarted : Window
    {

        public GettingStartedGettingStarted()
        {
            this.InitializeComponent();
            // >> radpropertygrid-getting-started-getting-started-block_2-cs
            this.PropertyGrid1.Item = new Employee()
            {
                FirstName = "Sarah",
                LastName = "Blake",
                Occupation = "Supplied Manager",
                StartingDate = new DateTime(2005, 04, 12),
                IsMarried = true,
                Salary = 3500,
                Gender = Gender.Female
            };
            // << radpropertygrid-getting-started-getting-started-block_2-cs
        }

        private class Employee
        {
            public Employee()
            {
            }

            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Occupation { get; set; }
            public DateTime StartingDate { get; set; }
            public bool IsMarried { get; set; }
            public int Salary { get; set; }
            public object Gender { get; set; }
        }

        private class Gender
        {
            public static object Female { get; internal set; }
        }
    }
}