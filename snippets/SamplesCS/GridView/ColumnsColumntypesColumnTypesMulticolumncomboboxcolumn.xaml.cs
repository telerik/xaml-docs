using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ColumnsColumntypesColumnTypesMulticolumncomboboxcolumn : Window
    {
        public ColumnsColumntypesColumnTypesMulticolumncomboboxcolumn()
        {
            this.InitializeComponent();
        }

        // >> radgridview-columns-columntypes-column-types-multicolumncomboboxcolumn-example_1_defining_the_models_and_viewmodel-cs
        public class Employee
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public string Title { get; set; }
            public string City { get; set; }
            public string Country { get; set; }
        }

        public class Department
        {
            public int ID { get; set; }
            public int EmployeeID { get; set; }
            public string Name { get; set; }

            public ObservableCollection<Employee> Employees
            {
                get
                {
                    var countries = new ObservableCollection<Employee>();
                    for (int i = 0; i < 10; i++)
                    {
                        Employee employee = new Employee();
                        employee.ID = i;
                        employee.Name = "Name " + i;
                        employee.Title = "Title " + i;
                        employee.City = "City " + i;
                        employee.Country = "Country " + i;

                        countries.Add(employee);
                    }

                    return countries;
                }
            }
        }

        public class MyViewModel : ViewModelBase
        {
            public ObservableCollection<Department> Departments
            {
                get
                {
                    var locations = new ObservableCollection<Department>();
                    for (int i = 0; i < 10; i++)
                    {
                        Department department = new Department();
                        department.ID = i;
                        department.EmployeeID = i;
                        department.Name = "Department " + i;
                        locations.Add(department);
                    }

                    return locations;
                }
            }
        }
        // << radgridview-columns-columntypes-column-types-multicolumncomboboxcolumn-example_1_defining_the_models_and_viewmodel-cs
    }
}