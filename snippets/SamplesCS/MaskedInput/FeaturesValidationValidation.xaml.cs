using Telerik.Windows.Controls;
using System;
using System.ComponentModel.DataAnnotations;
using System.Windows;

namespace WpfApplication.SamplesCS.MaskedInput
{
    public partial class FeaturesValidationValidation : Window
    {
        public FeaturesValidationValidation()
        {
            this.InitializeComponent();
        }

        // >> radmaskedinput-features-validation-validation-block_1-cs
        public class DataValidationViewModel : ViewModelBase
        {
            private double doubleValue;
            private string stringValue;
            private decimal decimalValue;
            private DateTime dateTimeValue;
            [Range(-100d, 100d)]
            public double DoubleValue
            {
                get { return doubleValue; }
                set
                {
                    doubleValue = value;
                    this.OnPropertyChanged("DoubleValue");
                }
            }
            [Range(typeof(decimal), "-100", "100")]
            public decimal DecimalValue
            {
                get { return decimalValue; }
                set
                {
                    decimalValue = value;
                    this.OnPropertyChanged("DecimalValue");
                }
            }
            [Range(typeof(DateTime), "01.01.1900", "01.01.2099")]
            public DateTime DateTimeValue
            {
                get { return dateTimeValue; }
                set
                {
                    dateTimeValue = value;
                    this.OnPropertyChanged("DateTimeValue");
                }
            }
            [StringLength(6)]
            [Required()]
            public string StringValue
            {
                get { return stringValue; }
                set
                {
                    stringValue = value;
                    this.OnPropertyChanged("StringValue");
                }
            }
        }
        // << radmaskedinput-features-validation-validation-block_1-cs

        private void Block3Method()
        {
            // >> radmaskedinput-features-validation-validation-block_3-cs
            this.DataContext = new DataValidationViewModel();
            // << radmaskedinput-features-validation-validation-block_3-cs
        }

    }
}