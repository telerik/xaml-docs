using Telerik.Windows.Controls;
using System;
using System.ComponentModel.DataAnnotations;
using System.Windows;

namespace WpfApplication.SamplesCS.MaskedInput
{
    public partial class FeaturesValidationRegex : Window
    {
        public FeaturesValidationRegex()
        {
            this.InitializeComponent();
        }

        // >> radmaskedinput-features-validation-regex-block_1-cs
        public class DataAnnotationAttributesValidationViewModel : ViewModelBase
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
                    Validator.ValidateProperty(value, new ValidationContext(this, null, null) { MemberName = "DoubleValue" });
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
                    Validator.ValidateProperty(value, new ValidationContext(this, null, null) { MemberName = "DecimalValue" });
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
                    Validator.ValidateProperty(value, new ValidationContext(this, null, null) { MemberName = "DateTimeValue" });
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
                    Validator.ValidateProperty(value, new ValidationContext(this, null, null) { MemberName = "StringValue" });
                    stringValue = value;
                    this.OnPropertyChanged("StringValue");
                }
            }
        }
        // << radmaskedinput-features-validation-regex-block_1-cs

        private void Block3Method()
        {
            // >> radmaskedinput-features-validation-regex-block_3-cs
            this.DataContext = new DataAnnotationAttributesValidationViewModel();
            // << radmaskedinput-features-validation-regex-block_3-cs
        }

        // >> radmaskedinput-features-validation-regex-block_4-cs
        public class MaskedInputViewModel : ViewModelBase
        {
            private string email = "username@email.com";
            /// <summary>
            ///     Gets or sets the email.
            /// </summary>
            [RegularExpression(@"\b[a-z0-9._%-]+@[a-z0-9.-]+\.[a-z]{2,4}\b", ErrorMessage = "Invalid Email Address.")]
            public string Email
            {
                get
                {
                    return this.email;
                }
                set
                {
                    if (this.email != value)
                    {
                        Validator.ValidateProperty(value, new ValidationContext(this, null, null) { MemberName = "Email" });
                        this.email = value;
                        OnPropertyChanged("Email");
                    }
                }
            }
            private string webAddress = "http://www.sampleaddress.com";
            /// <summary>
            ///     Gets or sets the webAddress.
            /// </summary>
            [RegularExpression(@"http://www.+\b[a-z0-9._%-]+\.[a-z]{2,4}\b", ErrorMessage = "Invalid Web Address.")]
            public string WebAddress
            {
                get
                {
                    return this.webAddress;
                }
                set
                {
                    if (this.webAddress != value)
                    {
                        Validator.ValidateProperty(value, new ValidationContext(this, null, null) { MemberName = "WebAddress" });
                        this.webAddress = value;
                        OnPropertyChanged("WebAddress");
                    }
                }
            }
        }
        // << radmaskedinput-features-validation-regex-block_4-cs

    }
}

namespace MaskedInputValidation
{
    public class MaskedInputViewModel
    {
        public string Email { get; set; }
        public string WebAddress { get; set; }
    }
}