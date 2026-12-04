using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls.Expressions;
using Telerik.Windows.Documents.RichTextBoxCommands;

namespace WpfApplication.SamplesCS.ExpressionEditor
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
        }

        // >> radexpressioneditor-getting-started-example_2-cs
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
            public Employee()
            {
            }
            public static ObservableCollection<Employee> GetEmployees()
            {
                ObservableCollection<Employee> employees = new ObservableCollection<Employee>();
                employees.Add(new Employee() { FirstName = "Sarah", LastName = "Blake", Occupation = "Supplied Manager", StartingDate = new DateTime(2005, 04, 12), IsMarried = true, Salary = 3500 });
                employees.Add(new Employee() { FirstName = "Jane", LastName = "Simpson", Occupation = "Security", StartingDate = new DateTime(2008, 12, 03), IsMarried = true, Salary = 2000 });
                employees.Add(new Employee() { FirstName = "John", LastName = "Peterson", Occupation = "Consultant", StartingDate = new DateTime(2005, 04, 12), IsMarried = false, Salary = 2600 });
                employees.Add(new Employee() { FirstName = "Peter", LastName = "Bush", Occupation = "Cashier", StartingDate = new DateTime(2005, 04, 12), IsMarried = true, Salary = 2300 });
                return employees;
            }
        }
        // << radexpressioneditor-getting-started-example_2-cs

        // >> radexpressioneditor-getting-started-example_3-cs
        public class MyViewModel
        {
            private ObservableCollection<Employee> employees;
            public ObservableCollection<Employee> Employees
            {
                get
                {
                    if (this.employees == null)
                    {
                        this.employees = Employee.GetEmployees();
                    }
                    return this.employees;
                }
            }
        }
        // << radexpressioneditor-getting-started-example_3-cs

        // >> radexpressioneditor-getting-started-example_7-cs
        void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            this.expressionEditor.OnApplyTemplate();

            ExpressionTextBox expressionTextBox = ((ExpressionTextBox)this.expressionEditor.Template.FindName("PART_ExpressionNodeEditor", this.expressionEditor));
            RadRichTextBox radRichTextBox = ((RadRichTextBox)expressionTextBox.Template.FindName("RichTextBox", expressionTextBox));

            radRichTextBox.CommandExecuting += radRichTextBox_CommandExecuting;
        }

        void radRichTextBox_CommandExecuting(object sender, CommandExecutingEventArgs e)
        {
            RadRichTextBox radRichTextBox = (RadRichTextBox)sender;

            if (e.Command is PasteCommand)
            {
                e.Cancel = true;
                radRichTextBox.Insert(Clipboard.GetText());
            }
        }
        // << radexpressioneditor-getting-started-example_7-cs
    }
}