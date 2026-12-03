using Telerik.Windows.Controls;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading;
using System.Windows;

namespace WpfApplication.SamplesCS.BusyIndicator
{
    public partial class HowToIntegrateWithServicesAndRadwindow : Window
    {
        public HowToIntegrateWithServicesAndRadwindow()
        {
            this.InitializeComponent();
        }

        // >> radbusyindicator-how-to-integrate-with-services-and-radwindow-retrieved_sample_data-cs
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
            public int Age
            {
                get;
                set;
            }
            public bool Married
            {
                get;
                set;
            }
        }
        // << radbusyindicator-how-to-integrate-with-services-and-radwindow-retrieved_sample_data-cs

        // >> radbusyindicator-how-to-integrate-with-services-and-radwindow-employeeservice_class-cs
        public class EmployeeService
        {
            public static ObservableCollection<Employee> GetEmployees()
            {
                ObservableCollection<Employee> employees = new ObservableCollection<Employee>();
                Employee employee = new Employee();
                employee.FirstName = "Maria";
                employee.LastName = "Anders";
                employee.Married = true;
                employee.Age = 24;
                employees.Add(employee);        //...
                Thread.Sleep(employees.Count * 100);
                return employees;
            }
        }
        // << radbusyindicator-how-to-integrate-with-services-and-radwindow-employeeservice_class-cs
        /*
                // >> radbusyindicator-how-to-integrate-with-services-and-radwindow-backgroundworker_usage-cs
                    public partial class RadWindow1
                    {      
                        private BackgroundWorker worker = new BackgroundWorker();
                        public RadBusyIndicatorExample()
                        {
                            InitializeComponent();
                            this.radWindow.Show();
                            worker.DoWork += this.WorkerDoWork;
                            worker.RunWorkerCompleted += WorkerRunWorkerCompleted;            
                        }
                        private void WorkerDoWork( object sender, DoWorkEventArgs e )
                        {
                            e.Result = EmployeeService.GetEmployees();            
                        }
                        private void UpdateGridDataSource( ObservableCollection<Employee> employees )
                        {
                            this.radGridView.ItemsSource = employees;
                            this.radBusyIndicator.IsBusy = false;
                        }

                        void WorkerRunWorkerCompleted( object sender, RunWorkerCompletedEventArgs e )
                        {
                            Dispatcher.BeginInvoke( new Action<ObservableCollection<Employee>>( this.UpdateGridDataSource ), e.Result );
                        }

                        private void LoadDataButton_Click( object sender, RoutedEventArgs e )
                        {
                            if ( !worker.IsBusy )
                            {
                                this.radBusyIndicator.IsBusy = true;
                                worker.RunWorkerAsync();
                            }
                        }
                    }
                // << radbusyindicator-how-to-integrate-with-services-and-radwindow-backgroundworker_usage-cs

                // >> radbusyindicator-how-to-integrate-with-services-and-radwindow-open_radwindow-cs
                    var radWindow = new RadWindow1();
                    radWindow.Show();
                // << radbusyindicator-how-to-integrate-with-services-and-radwindow-open_radwindow-cs
        */
    }
}