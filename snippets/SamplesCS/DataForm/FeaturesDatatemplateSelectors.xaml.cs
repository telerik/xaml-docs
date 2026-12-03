using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.DataForm
{
    public partial class FeaturesDatatemplateSelectors : Window
    {
        public FeaturesDatatemplateSelectors()
        {
            this.InitializeComponent();
        }
    }

    public class Employee
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public double Salary { get; set; }
        public Gender Gender { get; set; }


    }
    public enum Gender
    {
        Female, Male
    }
    // >> raddataform-features-datatemplate-selectors-example_2_defining_a_datatemplateselector-cs
    public class EmployeesEditTemplateSelector : DataTemplateSelector
    {
        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            Employee employee = item as Employee;
            if (employee == null)
            {
                return null;
            }
            else if (employee.Salary > 2500)
            {
                return this.BigSalaryTemplate;
            }
            else
            {
                return this.SmallSalaryTemplate;
            }
        }
        public DataTemplate BigSalaryTemplate { get; set; }
        public DataTemplate SmallSalaryTemplate { get; set; }
    }
    // << raddataform-features-datatemplate-selectors-example_2_defining_a_datatemplateselector-cs
}