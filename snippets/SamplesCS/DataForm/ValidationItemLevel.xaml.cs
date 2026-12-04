using Telerik.Windows.Controls;
using System.Windows;
// >> raddataform-validation-item-level-example_1_including_system_componentmodel_dataannotations-cs
using System.ComponentModel.DataAnnotations;
// << raddataform-validation-item-level-example_1_including_system_componentmodel_dataannotations-cs

namespace WpfApplication.SamplesCS.DataForm
{
    public partial class ValidationItemLevel : Window
    {
        public ValidationItemLevel()
        {
            this.InitializeComponent();
        }

        private void OnPropertyChanged(string propertyName)
        {
        }

        // >> raddataform-validation-item-level-example_2_creating_an_employee_class_with_validation_attributes-cs
        public class Employee
        {
            [Required]
            public string FirstName { get; set; }
            [Required(ErrorMessage = "LastName is required")]
            public string LastName { get; set; }
            [Range(21, 70)]
            public int Age { get; set; }
            [RegularExpression("[a-z]#[0-9]*")]
            public string EmployeeID { get; set; }
        }
        // << raddataform-validation-item-level-example_2_creating_an_employee_class_with_validation_attributes-cs

        // >> raddataform-validation-item-level-example_3_set_validation_through_data_dataannotations-cs
        private string firstName;

        [Required]
        public string FirstName
        {
            get { return this.firstName; }
            set
            {
                if (value != this.firstName)
                {
                    ValidationContext validationContext = new ValidationContext(this, null, null);
                    validationContext.MemberName = "FirstName";
                    Validator.ValidateProperty(value, validationContext);
                    this.firstName = value;
                    this.OnPropertyChanged("FirstName");
                }
            }
        }
        // << raddataform-validation-item-level-example_3_set_validation_through_data_dataannotations-cs
    }
}