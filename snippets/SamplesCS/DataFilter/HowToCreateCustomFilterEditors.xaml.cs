using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls.Data.DataFilter;

namespace WpfApplication.SamplesCS.DataFilter
{
    public partial class HowToCreateCustomFilterEditors : Window
    {
        public HowToCreateCustomFilterEditors()
        {
            this.InitializeComponent();
        }
    }

    // >> raddatafilter-how-to-create-custom-filter-editors-block_2-cs
    public class EditorTemplateRule
    {
        private string propertyName;
        private DataTemplate dataTemplate;

        public string PropertyName
        {
            get
            {
                return this.propertyName;
            }
            set
            {
                this.propertyName = value;
            }
        }
        public DataTemplate DataTemplate
        {
            get
            {
                return this.dataTemplate;
            }
            set
            {
                this.dataTemplate = value;
            }
        }
    }
    // << raddatafilter-how-to-create-custom-filter-editors-block_2-cs

    // >> raddatafilter-how-to-create-custom-filter-editors-block_3-cs
    public class MyEditorTemplateSelector : DataTemplateSelector
    {
        private List<EditorTemplateRule> editorTemplateRules;

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            ItemPropertyDefinition propertyDefinition = (ItemPropertyDefinition)item;

            foreach (EditorTemplateRule rule in this.EditorTemplateRules)
            {
                if (rule.PropertyName == propertyDefinition.PropertyName)
                    return rule.DataTemplate;
            }

            return base.SelectTemplate(item, container);
        }

        public List<EditorTemplateRule> EditorTemplateRules
        {
            get
            {
                if (this.editorTemplateRules == null)
                    this.editorTemplateRules = new List<EditorTemplateRule>();

                return this.editorTemplateRules;
            }
        }
    }
    // << raddatafilter-how-to-create-custom-filter-editors-block_3-cs

    public class EditorTemplateSelector : MyEditorTemplateSelector
    {
    }

    // >> raddatafilter-how-to-create-custom-filter-editors-block_5-cs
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
    // << raddatafilter-how-to-create-custom-filter-editors-block_5-cs

    public static class SampleData
    {
        public static ObservableCollection<Employee> GetEmployees()
        {
            return new ObservableCollection<Employee>();
        }

        public static ObservableCollection<Employee> GetData()
        {
            return new ObservableCollection<Employee>();
        }
    }

    public class HowToCreateCustomFilterEditorsHelper
    {
        private void CreateEmployeesExample()
        {
            // >> raddatafilter-how-to-create-custom-filter-editors-block_6-cs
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
            // << raddatafilter-how-to-create-custom-filter-editors-block_6-cs
        }
    }
}