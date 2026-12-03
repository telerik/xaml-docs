using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.DataFilter
{
    public partial class DatafilterGettingStarted : Window
    {
        public DatafilterGettingStarted()
        {
            this.InitializeComponent();
        }

        // >> raddatafilter-datafilter-getting-started-example_3_defining_the_employee_class-cs
        public class Employee
        {
            public Employee(string name, string companyName, string title)
            {
                this.Name = name;
                this.CompanyName = companyName;
                this.Title = title;
            }
            public string Name
            {
                get;
                set;
            }
            public string CompanyName
            {
                get;
                set;
            }
            public string Title
            {
                get;
                set;
            }
        }
        // << raddatafilter-datafilter-getting-started-example_3_defining_the_employee_class-cs

        // >> raddatafilter-datafilter-getting-started-example_5_creating_a_collection_of_employees-cs
        private void CreateEmployeesCollection()
        {
            ObservableCollection<Employee> employees = new ObservableCollection<Employee>();
            employees.Add(new Employee("Maria Anders", "Alfreds Futterkiste", "Sales Representative"));
            employees.Add(new Employee("Ana Trujillo", "Ana Trujillo Emparedados y helados", "Owner"));
            employees.Add(new Employee("Antonio Moreno", "Antonio Moreno Taqueria", "Owner"));
            employees.Add(new Employee("Thomas Hardy", "Around the Horn", "Sales Representative"));
            employees.Add(new Employee("Hanna Moos", "Blauer See Delikatessen", "Sales Representative"));
            employees.Add(new Employee("Frederique Citeaux", "Blondesddsl pere et fils", "Marketing Manager"));
            employees.Add(new Employee("Martin Sommer", "Bolido Comidas preparadas", "Owner"));
            employees.Add(new Employee("Laurence Lebihan", "Bon app'", "Owner"));
            employees.Add(new Employee("Elizabeth Lincoln", "Bottom-Dollar Markets", "Accounting manager"));
            employees.Add(new Employee("Victoria Ashworth", "B's Beverages", "Sales representative"));
            this.radDataFilter.Source = employees;
        }
        // << raddatafilter-datafilter-getting-started-example_5_creating_a_collection_of_employees-cs
    }
}