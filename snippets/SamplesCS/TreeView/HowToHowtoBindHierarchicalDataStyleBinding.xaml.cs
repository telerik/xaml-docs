using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class HowToHowtoBindHierarchicalDataStyleBinding : Window
    {
        public HowToHowtoBindHierarchicalDataStyleBinding()
        {
            this.InitializeComponent();
        }

        // >> radtreeview-how-to-howto-bind-hierarchical-data-style-binding-block_1-cs
        public class Person
        {
            public Person()
            {
            }
            public string Name
            {
                get;
                set;
            }
            public bool Selected
            {
                get;
                set;
            }
        }
        // << radtreeview-how-to-howto-bind-hierarchical-data-style-binding-block_1-cs

        // >> radtreeview-how-to-howto-bind-hierarchical-data-style-binding-block_3-cs
        public class Department
        {
            public Department()
            {
                this.Employees = new List<Person>();
            }
            public string Name
            {
                get;
                set;
            }
            public bool Selected
            {
                get;
                set;
            }
            public bool Expanded
            {
                get;
                set;
            }
            public List<Person> Employees
            {
                get;
                set;
            }
        }
        // << radtreeview-how-to-howto-bind-hierarchical-data-style-binding-block_3-cs

        // >> radtreeview-how-to-howto-bind-hierarchical-data-style-binding-block_5-cs
        public class Organization
        {
            public Organization()
            {
                this.Departments = new List<Department>();
            }
            public string Name
            {
                get;
                set;
            }
            public bool Selected
            {
                get;
                set;
            }
            public bool Expanded
            {
                get;
                set;
            }
            public List<Department> Departments
            {
                get;
                set;
            }
        }
        // << radtreeview-how-to-howto-bind-hierarchical-data-style-binding-block_5-cs

        // >> radtreeview-how-to-howto-bind-hierarchical-data-style-binding-block_7-cs
        public class DataSource : List<Organization>
        {
            public DataSource()
            {
                Organization telerik = new Organization()
                {
                    Name = "Telerik"
                };
                Department silverlight = new Department()
                {
                    Name = "Silverlight"
                };
                Department wpf = new Department()
                {
                    Name = "WPF"
                };
                telerik.Departments.Add(silverlight);
                telerik.Departments.Add(wpf);
                silverlight.Employees.Add(new Person()
                {
                    Name = "John"
                });
                silverlight.Employees.Add(new Person()
                {
                    Name = "Ben"
                });
                silverlight.Employees.Add(new Person()
                {
                    Name = "Ann"
                });
                wpf.Employees.Add(new Person()
                {
                    Name = "Karoline"
                });
                wpf.Employees.Add(new Person()
                {
                    Name = "Simone"
                });
                wpf.Employees.Add(new Person()
                {
                    Name = "Eduard"
                });
                this.Add(telerik);
            }
        }
        // << radtreeview-how-to-howto-bind-hierarchical-data-style-binding-block_7-cs

    }

    class DataSource
    { }

    class Person
    {

    }
    class Department
    {

    }
    class Organization
    {

    }
}

namespace WpfApplication.SamplesCS.TreeView.HowToHowtoBindHierarchicalDataStyleBindingBlock14
{
    using System.Collections.Generic;
    using Organization = WpfApplication.SamplesCS.TreeView.HowToHowtoBindHierarchicalDataStyleBinding.Organization;
    using Department = WpfApplication.SamplesCS.TreeView.HowToHowtoBindHierarchicalDataStyleBinding.Department;
    using Person = WpfApplication.SamplesCS.TreeView.HowToHowtoBindHierarchicalDataStyleBinding.Person;

    public class DataSource : List<Organization>
    {
        // >> radtreeview-how-to-howto-bind-hierarchical-data-style-binding-block_14-cs
        public DataSource()
        {
            Organization telerik = new Organization()
            {
                Name = "Telerik",
                Expanded = true,
                Selected = false
            };
            Department silverlight = new Department()
            {
                Name = "Silverlight",
                Expanded = true,
                Selected = false
            };
            Department wpf = new Department()
            {
                Name = "WPF",
                Expanded = false,
                Selected = false
            };
            telerik.Departments.Add(silverlight);
            telerik.Departments.Add(wpf);
            silverlight.Employees.Add(new Person()
            {
                Name = "John",
                Selected = true
            });
            silverlight.Employees.Add(new Person()
            {
                Name = "Ben",
                Selected = false
            });
            silverlight.Employees.Add(new Person()
            {
                Name = "Ann",
                Selected = false
            });
            wpf.Employees.Add(new Person()
            {
                Name = "Karoline",
                Selected = false
            });
            wpf.Employees.Add(new Person()
            {
                Name = "Simone",
                Selected = false
            });
            wpf.Employees.Add(new Person()
            {
                Name = "Eduard",
                Selected = false
            });
            this.Add(telerik);
        }
        // << radtreeview-how-to-howto-bind-hierarchical-data-style-binding-block_14-cs
    }
}
