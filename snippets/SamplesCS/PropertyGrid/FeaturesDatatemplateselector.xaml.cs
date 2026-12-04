using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls.Data.PropertyGrid;

namespace WpfApplication.SamplesCS.PropertyGrid
{
    public partial class FeaturesDatatemplateselector : Window
    {
        public FeaturesDatatemplateselector()
        {
            this.InitializeComponent();
        }


    }
    public class Department
    {
    }

    // >> radpropertygrid-features-datatemplateselector-block_1-cs
    public class Customer
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public Department Department { get; set; }
    }

    public class FieldTemplateSelector : DataTemplateSelector
    {
        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            PropertyDefinition propDef = item as PropertyDefinition;
            if (propDef.DisplayName == "PhoneNumber")
            {
                return this.PhoneNumberDataTemplate;
            }
            if (propDef.SourceProperty.PropertyType == typeof(string))
            {
                return this.StringDataTemplate;
            }
            return null;
        }

        public DataTemplate PhoneNumberDataTemplate { get; set; }
        public DataTemplate StringDataTemplate { get; set; }
    }
    // << radpropertygrid-features-datatemplateselector-block_1-cs
}