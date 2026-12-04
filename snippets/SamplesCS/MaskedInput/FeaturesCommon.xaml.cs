using Telerik.Windows.Controls;
using System;
using System.Windows;
using System.Windows.Data;

namespace WpfApplication.SamplesCS.MaskedInput
{
    // >> radmaskedinput-features-common-block_3-cs
    public class NumericValueToTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value != null)
            {
                double doubleValue = 0d;
                decimal decimalValue = 0m;
                if (double.TryParse(value.ToString(), System.Globalization.NumberStyles.Number, culture, out doubleValue))
                {
                    return "Double Value: " + doubleValue.ToString("n4");
                }
                else if (decimal.TryParse(value.ToString(), System.Globalization.NumberStyles.Any, culture, out decimalValue))
                {
                    return "Decimal Value: " + decimalValue.ToString("c4");
                }
                else return value.ToString();
            }
            else
            {
                return value;
            }
        }
        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    // << radmaskedinput-features-common-block_3-cs

    public partial class FeaturesCommon : Window
    {
        public FeaturesCommon()
        {
            this.InitializeComponent();
        }

    }
}