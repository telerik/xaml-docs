using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System;

namespace WpfApplication.SamplesCS.TaskBoard
{
    public partial class PopulatingWithDataDataBindingToObject : Window
    {
        public PopulatingWithDataDataBindingToObject()
        {
            this.InitializeComponent();
        }

        // >> radtaskboard-populating-with-data-data-binding-to-object-block_1-cs
        public class Task
        {
            public Employee Assignee { get; set; }
            public string Header { get; set; }
            public string Description { get; set; }
            public string State { get; set; }
            public bool ShowIndicator { get; set; }
            public string CategoryName { get; set; }
            public List<object> Tags { get; set; }
        }
        public class Employee
        {
            public int Id { get; set; }
            public string IconPath { get; set; }
            public string Name { get; set; }
        }
        public class MainViewModel
        {
            private List<Employee> _employees;
            public ObservableCollection<Task> Tasks { get; set; }
            public MainViewModel()
            {
                Tasks = GetCustomTasks2();
            }
            public List<Employee> Employess
            {
                get
                {
                    if (_employees == null)
                    {
                        _employees = new List<Employee>
                    {
                        new Employee() { Id = 1, Name ="Bella", IconPath= @"/Project_NameSpace;component/Images/Bella.jpg"},
                        new Employee() { Id = 2, Name ="Smith", IconPath= @"/Project_NameSpace;component/Images/Smith.jpg" },
                        new Employee() { Id = 3, Name ="John",IconPath= @"/Project_NameSpace;component/Images/John.jpg" },
                    };
                    }
                    return _employees;
                }
            }
            private ObservableCollection<Task> GetCustomTasks2()
            {
                ObservableCollection<Task> tasks = new ObservableCollection<Task>
            {
                new Task()
                {
                    Assignee = this.Employess[0],
                    Header = "RadDocking: Create Unit Test ",
                    Description = "Add Unit Tests",
                    State = "Done",
                    CategoryName = "Low",
                    ShowIndicator = true,
                    Tags = new List<object>(){ ".Net Core", "R3" }
                },

                new Task()
                {
                    Assignee = this.Employess[1],
                    Header = "RadPanelBar: IsExpanded property is not respected",
                    Description = "Fix Bug",
                    State = "Not Done",
                    CategoryName = "Medium",
                    ShowIndicator= true,
                    Tags = new List<object>(){ "Important", "R2" }
                },

                new Task()
                {
                    Assignee = this.Employess[2],
                    Header = "RadChartView: Implement Animation Feature",
                    Description = "Implement animations for all series in RadChartView",
                    State = "In Progress",
                    CategoryName = "High",
                    ShowIndicator = true,
                    Tags = new List<object>(){ "R1", DateTime.Now }
                }
            };
                return tasks;
            }
        }
        // << radtaskboard-populating-with-data-data-binding-to-object-block_1-cs

    }
}