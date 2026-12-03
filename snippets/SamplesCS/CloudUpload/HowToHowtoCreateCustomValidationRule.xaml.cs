using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.CloudUpload
{
    public partial class HowToHowtoCreateCustomValidationRule : Window
    {
        public HowToHowtoCreateCustomValidationRule()
        {
            this.InitializeComponent();
        }
    }

    // >> radcloudupload-how-to-howto-create-custom-validation-rule-block_1-cs
    public class MyValidationRule : ValidationRule
    {
        public override ValidationResult Validate(object value, System.Globalization.CultureInfo cultureInfo)
        {
            var fileName = (string)value;
            if (fileName.Contains("_"))
            {
                return new ValidationResult(false, "You can not upload files containing underscore ('_') in their name.");
            }
            return new ValidationResult(true, null);
        }
    }
    // << radcloudupload-how-to-howto-create-custom-validation-rule-block_1-cs
}