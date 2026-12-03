using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using System;

namespace WpfApplication.SamplesCS.TreeMap
{
    public partial class GettingStartedGettingStartedTreemap : Window
    {
        public GettingStartedGettingStartedTreemap()
        {
            this.InitializeComponent();
        }

        // >> radtreemap-getting-started-getting-started-treemap-block_1-cs
        public class Team
        {
            public string Name { get; set; }
            public ObservableCollection<Manager> Managers { get; set; }
            public int ManagersCount
            {
                get { return this.Managers.Count; }
            }
        }

        public class Manager
        {
            public string Name { get; set; }
            public ObservableCollection<Employee> Employees { get; set; }
            public int EmployeesCount
            {
                get { return this.Employees.Count; }
            }
        }

        public class Employee
        {
            public string Name { get; set; }
            public double Salary { get; set; }
        }
        // << radtreemap-getting-started-getting-started-treemap-block_1-cs

        // >> radtreemap-getting-started-getting-started-treemap-block_2-cs
        public ObservableCollection<Team> GetData()
        {
            Random r = new Random();
            var teams = new ObservableCollection<Team>();
            for (int i = 0; i < 3; i++)
            {
                var team = new Team() { Name = "Team " + i, Managers = new ObservableCollection<Manager>() };
                for (int k = 0; k < 2; k++)
                {
                    var manager = new Manager() { Name = "Manager " + k, Employees = new ObservableCollection<Employee>() };
                    int employeesCount = r.Next(3, 6);
                    for (int y = 0; y < 3; y++)
                    {
                        manager.Employees.Add(new Employee() { Name = "Employee " + y, Salary = r.Next(3000, 10000) });
                    }
                    team.Managers.Add(manager);
                }
                teams.Add(team);
            }

            return teams;
        }
        // << radtreemap-getting-started-getting-started-treemap-block_2-cs

    }
}