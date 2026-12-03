using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.DataForm
{
    public partial class GettingStartedGettingStarted : Window
    {
        public GettingStartedGettingStarted()
        {
            this.InitializeComponent();
        }

        // >> raddataform-getting-started-getting-started-example_2_creating_an_employee_class_with_some_exposed_properties-cs
        public class Employee
        {
            public string FirstName
            {
                get;
                set;
            }
            public string LastName
            {
                get;
                set;
            }
            public string Occupation
            {
                get;
                set;
            }
            public DateTime StartingDate
            {
                get;
                set;
            }
            public bool IsMarried
            {
                get;
                set;
            }
            public int Salary
            {
                get;
                set;
            }
            public Gender Gender
            {
                get;
                set;
            }
        }
        // << raddataform-getting-started-getting-started-example_2_creating_an_employee_class_with_some_exposed_properties-cs

        // >> raddataform-getting-started-getting-started-example_3_create_gender_enumeration-cs
        public enum Gender
        {
            Female,
            Male
        }
        // << raddataform-getting-started-getting-started-example_3_create_gender_enumeration-cs

        private void BindSingleItem()
        {
            // >> raddataform-getting-started-getting-started-example_4_binding_a_single_item_to_raddataform-cs
            Employee employee = new Employee()
            {
                FirstName = "Sarah",
                LastName = "Blake",
                Occupation = "Supplied Manager",
                StartingDate = new DateTime(2005, 04, 12),
                IsMarried = true,
                Salary = 3500,
                Gender = Gender.Female
            };
            this.RadDataForm1.CurrentItem = employee;
            // << raddataform-getting-started-getting-started-example_4_binding_a_single_item_to_raddataform-cs
        }

        // >> raddataform-getting-started-getting-started-example_5_creating_an_employeeservice_class_with_a_static_getemployees_method-cs
        public class EmployeeService
        {
            public static ObservableCollection<Employee> GetEmployees()
            {
                ObservableCollection<Employee> employees = new ObservableCollection<Employee>();
                employees.Add(new Employee()
                {
                    FirstName = "Sarah",
                    LastName = "Blake",
                    Occupation = "Supplied Manager",
                    StartingDate = new DateTime(2005, 04, 12),
                    IsMarried = true,
                    Salary = 3500,
                    Gender = Gender.Female
                });
                employees.Add(new Employee()
                {
                    FirstName = "Jane",
                    LastName = "Simpson",
                    Occupation = "Security",
                    StartingDate = new DateTime(2008, 12, 03),
                    IsMarried = true,
                    Salary = 2000,
                    Gender = Gender.Female
                });
                employees.Add(new Employee()
                {
                    FirstName = "John",
                    LastName = "Peterson",
                    Occupation = "Consultant",
                    StartingDate = new DateTime(2005, 04, 12),
                    IsMarried = false,
                    Salary = 2600,
                    Gender = Gender.Male
                });
                employees.Add(new Employee()
                {
                    FirstName = "Peter",
                    LastName = "Bush",
                    Occupation = "Cashier",
                    StartingDate = new DateTime(2005, 04, 12),
                    IsMarried = true,
                    Salary = 2300,
                    Gender = Gender.Male
                });
                return employees;
            }
        }
        // << raddataform-getting-started-getting-started-example_5_creating_an_employeeservice_class_with_a_static_getemployees_method-cs

        private void SetItemsSource()
        {
            // >> raddataform-getting-started-getting-started-example_6_set_the_itemssource_of_the_raddataform_to_the_observable_collection-cs
            this.RadDataForm1.ItemsSource = EmployeeService.GetEmployees();
            // << raddataform-getting-started-getting-started-example_6_set_the_itemssource_of_the_raddataform_to_the_observable_collection-cs
        }
    }
}