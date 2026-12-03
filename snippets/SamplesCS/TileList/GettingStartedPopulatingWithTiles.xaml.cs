using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.TileList
{
    public partial class GettingStartedPopulatingWithTiles : Window
    {
        public GettingStartedPopulatingWithTiles()
        {
            this.InitializeComponent();

            // >> radtilelist-getting-started-populating-with-tiles-block_6-cs
            this.RadTileList.ItemsSource = EmployeeService.GetEmployees();
            // << radtilelist-getting-started-populating-with-tiles-block_6-cs
        }

        // >> radtilelist-getting-started-populating-with-tiles-block_1-cs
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
            public int Salary
            {
                get;
                set;
            }
        }
        // << radtilelist-getting-started-populating-with-tiles-block_1-cs

        // >> radtilelist-getting-started-populating-with-tiles-block_3-cs
        public class EmployeeService
        {
            public EmployeeService()
            { }

            public static ObservableCollection<Employee> GetEmployees()
            {
                ObservableCollection<Employee> employees = new ObservableCollection<Employee>();
                employees.Add(new Employee() { FirstName = "Sarah", LastName = "Blake", Occupation = "Suppliess Manager", Salary = 3500 });
                employees.Add(new Employee() { FirstName = "Jane", LastName = "Simpson", Occupation = "Security", Salary = 2000 });
                employees.Add(new Employee() { FirstName = "John", LastName = "Peterson", Occupation = "Consultant", Salary = 2600 });
                employees.Add(new Employee() { FirstName = "Peter", LastName = "Bush", Occupation = "Cashier", Salary = 2300 });
                return employees;
            }
        }
        // << radtilelist-getting-started-populating-with-tiles-block_3-cs



    }
}