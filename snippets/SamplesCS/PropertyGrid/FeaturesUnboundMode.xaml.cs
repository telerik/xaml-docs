using Telerik.Windows.Controls;
using System.Windows;
using System;

namespace WpfApplication.SamplesCS.PropertyGrid
{
    public partial class FeaturesUnboundMode : Window
    {
        public FeaturesUnboundMode()
        {
            this.InitializeComponent();
        }

        // >> radpropertygrid-features-unbound-mode-block_1-cs
        public class Employee
        {
            public string Name { get; set; }
            public DateTime HireDate { get; set; }
            public Department Department { get; set; }
        }
        public class Department
        {
            public string Name { get; set; }
            public int ID { get; set; }
        }
        // << radpropertygrid-features-unbound-mode-block_1-cs

        // >> radpropertygrid-features-unbound-mode-block_2-cs
        void SetModel()
        {
            this.rpg.Item = new Employee()
            {
                Name = "Nancy Davolio",
                HireDate = DateTime.Now,
                Department = new Department()
                {
                    ID = 1,
                    Name = "US Department"
                }
            };
        }


        // << radpropertygrid-features-unbound-mode-block_2-cs

    }
}