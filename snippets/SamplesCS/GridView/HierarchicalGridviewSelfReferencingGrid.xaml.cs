using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace WpfApplication.SamplesCS.GridView
{
    public class MyViewModel
    {
    }

    public partial class HierarchicalGridviewSelfReferencingGrid : Window
    {
        public HierarchicalGridviewSelfReferencingGrid()
        {
            this.InitializeComponent();
        }       
    }

    public class WrapperClass
    {

        // >> radgridview-hierarchical-gridview-self-referencing-grid-example_2_creating_the_viewmodel-cs
        public class MyViewModel
        {
            private ObservableCollection<Employee> employees;
            public ObservableCollection<Employee> Employees
            {
                get
                {
                    if (this.employees == null)
                    {
                        this.employees = EmployeeService.GetEmployees();
                    }

                    return this.employees;
                }
            }
        }

        public class EmployeeService
        {
            public static ObservableCollection<Employee> GetEmployees()
            {
                ObservableCollection<Employee> employees = new ObservableCollection<Employee>();

                employees.Add(new Employee()
                {
                    Name = "Sarah Blake",
                    Title = "Supplied Manager",
                    Id = 1,
                    ManagerId = null
                });
                employees.Add(new Employee()
                {
                    Id = 2,
                    ManagerId = 1,
                    Name = "Jane Simpson",
                    Title = "Security",
                });
                employees.Add(new Employee()
                {
                    Id = 3,
                    ManagerId = 1,
                    Name = "John Peterson",
                    Title = "Consultant"
                });
                employees.Add(new Employee()
                {
                    Id = 4,
                    ManagerId = 3,
                    Name = "Peter Bush",
                    Title = "Cashier"
                });
                employees.Add(new Employee()
                {
                    Id = 5,
                    ManagerId = 3,
                    Name = "Will Grigs",
                    Title = "Consultant"
                });

                return employees;
            }
        }

        public class Employee : INotifyPropertyChanged
        {
            public event PropertyChangedEventHandler PropertyChanged;

            private int id;
            private int? managerId;
            private string name;
            private string title;

            public int Id
            {
                get { return this.id; }
                set
                {
                    if (value != this.id)
                    {
                        this.id = value;
                        this.OnPropertyChanged("Id");
                    }
                }
            }

            public int? ManagerId
            {
                get { return this.managerId; }
                set
                {
                    if (value != this.managerId)
                    {
                        this.managerId = value;
                        this.OnPropertyChanged("ManagerId");
                    }
                }
            }


            public string Name
            {
                get { return this.name; }
                set
                {
                    if (value != this.name)
                    {
                        this.name = value;
                        this.OnPropertyChanged("Name");
                    }
                }
            }

            public string Title
            {
                get { return this.title; }
                set
                {
                    if (value != this.title)
                    {
                        this.title = value;
                        this.OnPropertyChanged("Title");
                    }
                }
            }

            public Employee()
            {

            }

            public Employee(int id, int managerId, string name, string title)
            {
                this.name = name;
                this.id = id;
                this.managerId = managerId;
                this.title = title;
            }

            protected virtual void OnPropertyChanged(PropertyChangedEventArgs args)
            {
                PropertyChangedEventHandler handler = this.PropertyChanged;
                if (handler != null)
                {
                    handler(this, args);
                }
            }

            private void OnPropertyChanged(string propertyName)
            {
                this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
            }
        }
        // << radgridview-hierarchical-gridview-self-referencing-grid-example_2_creating_the_viewmodel-cs
    }
}