using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace WpfApplication.SamplesCS.PropertyGrid
{
    public partial class FeaturesDataAnnotations : Window
    {
        public FeaturesDataAnnotations()
        {
            this.InitializeComponent();
            // >> radpropertygrid-features-data-annotations-block_3-cs
            this.propertyGrid1.Item = new Employee()
            {
                FirstName = "Sarah",
                LastName = "Blake",
                PhoneNum = "(555) 943-231",
                Occupation = "Supplies Manager",
                Salary = 3500,
                StartingDate = new DateTime(2005, 12, 4)
            };
            // << radpropertygrid-features-data-annotations-block_3-cs
        }

        // >> radpropertygrid-features-data-annotations-block_1-cs
        public class Employee
        {
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string PhoneNum { get; set; }
            public int Salary { get; set; }
            public string Occupation { get; set; }
            public DateTime StartingDate { get; set; }
        }
        // << radpropertygrid-features-data-annotations-block_1-cs



        // >> radpropertygrid-features-data-annotations-block_4-cs
        //Rename the StartingDate property to Year in the UI
        [Display(Name = "Year")]
        public DateTime StartingDate { get; set; }
        //Set a description to the FirstName property and categorize it to be from the group "Personal Information"
        [Display(Description = "Employee's first name.", GroupName = "Personal Information")]
        public string FirstName { get; set; }
        //Set a description to the LastName property and categorize it to be from the group "Personal Information"
        [Display(Description = "Employee's last name.", GroupName = "Personal Information")]
        public string LastName { get; set; }
        // << radpropertygrid-features-data-annotations-block_4-cs



    }
    class Wrapper3
    {
        // >> radpropertygrid-features-data-annotations-block_6-cs
        //Set StartingDate as Read-Only
        [ReadOnly(true)]
        public DateTime StartingDate { get; set; }
        // << radpropertygrid-features-data-annotations-block_6-cs
    }
    class Wrapper2
    {
        // >> radpropertygrid-features-data-annotations-block_5-cs
        //Hide StartingDate from the UI
        [Browsable(false)]
        public DateTime StartingDate { get; set; }
        // << radpropertygrid-features-data-annotations-block_5-cs


    }

    class WrapperClass
    {
        // >> radpropertygrid-features-data-annotations-block_7-cs
        [Display(Description = "Employee's first name.", GroupName = "Personal Information")]
        public string FirstName { get; set; }
        [Display(Description = "Employee's last name.", GroupName = "Personal Information")]
        public string LastName { get; set; }
        [Display(Name = "Occupation", GroupName = "Job Description")]
        public string Occupation { get; set; }
        [Browsable(false)]
        public int Salary { get; set; }
        [Display(Name = "Number", GroupName = "Job Description")]
        public string PhoneNum { get; set; }
        [ReadOnly(true)]
        public DateTime StartingDate { get; set; }
        // << radpropertygrid-features-data-annotations-block_7-cs }



    }
}