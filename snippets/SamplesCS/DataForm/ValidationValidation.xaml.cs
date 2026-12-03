using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.ComponentModel.DataAnnotations;

namespace WpfApplication.SamplesCS.DataForm
{
    public partial class ValidationValidation : Window
    {
        public ValidationValidation()
        {
            this.InitializeComponent();
        }
        RadDataForm DataForm1;

        // >> raddataform-validation-validation-example_1_handling_the_validatingitem_event-cs
        private void DataForm1_ValidatingItem(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var employer = this.DataForm1.CurrentItem as Employee;
            if (employer.Salary < 1000)
            {
                e.Cancel = true;
                RadWindow.Alert("You have to raise " + employer.LastName + " salary");
            }
        }
        // << raddataform-validation-validation-example_1_handling_the_validatingitem_event-cs
        private DateTime startingDate;
        // >> raddataform-validation-validation-example_2_perform_the_validation_inside_the_property_setter-cs
        public DateTime StartingDate
        {
            get
            {
                return this.startingDate;
            }
            set
            {
                if (value != this.startingDate)
                {
                    if (value > DateTime.Now)
                    {
                        throw new ValidationException("Starting date should not be earlier than 2011");
                    }
                    else
                    {
                        this.startingDate = value;
                        this.OnPropertyChanged("StartingDate");
                    }
                }
            }
        }
        // << raddataform-validation-validation-example_2_perform_the_validation_inside_the_property_setter-cs

        void OnPropertyChanged(string name) { }
    }
}