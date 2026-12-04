using Telerik.Windows.Controls;
using Telerik.Windows.Controls.MaskedInput;
using System.Windows;

namespace WpfApplication.SamplesCS.MaskedInput
{
    public partial class FeaturesValidationRegexValidation : Window
    {
        public FeaturesValidationRegexValidation()
        {
            this.InitializeComponent();
        }

        private RadMaskedTextInput maskedTextInput = new RadMaskedTextInput();

        private void Block4Method()
        {
            // >> radmaskedinput-features-validation-regex-validation-block_4-cs
            this.maskedTextInput.ValidationRegex = ValidationHelper.Email;
            // << radmaskedinput-features-validation-regex-validation-block_4-cs
        }

    }
}