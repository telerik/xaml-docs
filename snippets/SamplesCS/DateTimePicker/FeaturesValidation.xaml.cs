using Telerik.Windows.Controls;
using System;
using System.ComponentModel;
using System.Windows;

namespace WpfApplication.SamplesCS.DateTimePicker
{
    public partial class FeaturesValidation : Window
    {
        public FeaturesValidation()
        {
            this.InitializeComponent();
        }

        // >> raddatetimepicker-features-validation-example_1_view_model_with_validation_logic_implementation-cs
        public class ValidationViewModel : ViewModelBase, IDataErrorInfo
        {
            private DateTime date;
            public DateTime Date
            {
                get
                {
                    return this.date;
                }
                set
                {
                    if (this.date != value)
                    {
                        this.date = value;
                        this.OnPropertyChanged("Date");
                    }
                }
            }

            public string Error
            {
                get
                {
                    return null;
                }
            }

            public string this[string columnName]
            {
                get
                {
                    if (columnName == nameof(Date))
                    {
                        return this.ValidateDate();
                    }
                    return null;
                }
            }

            private string ValidateDate()
            {
                if ((this.date.DayOfWeek == DayOfWeek.Saturday) || (this.date.DayOfWeek == DayOfWeek.Sunday))
                {
                    return "This date is in the weekend. Please choose a weekday.";
                }
                return null;
            }
        }
        // << raddatetimepicker-features-validation-example_1_view_model_with_validation_logic_implementation-cs

        private class MainWindow : Window
        {
            private void InitializeComponent()
            {
            }

            // >> raddatetimepicker-features-validation-example_3_setting_the_view_model-cs
            public MainWindow()
            {
                InitializeComponent();
                this.DataContext = new ValidationViewModel() { Date = DateTime.Now };
            }
            // << raddatetimepicker-features-validation-example_3_setting_the_view_model-cs
        }
    }
}