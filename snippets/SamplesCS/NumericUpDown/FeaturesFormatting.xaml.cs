using Telerik.Windows.Controls;
using System.Windows;
using System.Globalization;

namespace WpfApplication.SamplesCS.NumericUpDown
{
    public partial class FeaturesFormatting : Window
    {
        public FeaturesFormatting()
        {
            this.InitializeComponent();
        }

        private class FormattingSample1
        {
            // >> radnumericupdown-features-formatting-block_1-cs
            private RadNumericUpDown TestMethod()
            {
                RadNumericUpDown numeric = new RadNumericUpDown();
                numeric.Value = 15.50;
                numeric.ValueFormat = ValueFormat.Numeric;
                numeric.NumberFormatInfo = new NumberFormatInfo() { NumberDecimalDigits = 0 };
                //ContentText is "16"
                return numeric;
            }
            // << radnumericupdown-features-formatting-block_1-cs
        }

        private class FormattingSample2
        {
            // >> radnumericupdown-features-formatting-block_3-cs
            private RadNumericUpDown TestMethod()
            {
                RadNumericUpDown numeric = new RadNumericUpDown();
                numeric.Value = 15.50;
                numeric.ValueFormat = ValueFormat.Currency;
                numeric.NumberFormatInfo = new NumberFormatInfo() { CurrencyDecimalDigits = 2 };
                //ContentText is "$15.50"
                return numeric;
            }
            // << radnumericupdown-features-formatting-block_3-cs
        }

        private class FormattingSample3
        {
            // >> radnumericupdown-features-formatting-block_5-cs
            private RadNumericUpDown TestMethod()
            {
                RadNumericUpDown numeric = new RadNumericUpDown();
                numeric.Value = 15.50;
                numeric.ValueFormat = ValueFormat.Percentage;
                numeric.NumberFormatInfo = new NumberFormatInfo() { PercentDecimalDigits = 1 };
                //ContentText is "%1500.5"
                return numeric;
            }
            // << radnumericupdown-features-formatting-block_5-cs
        }

        private class FormattingSample4
        {
            // >> radnumericupdown-features-formatting-block_7-cs
            private RadNumericUpDown TestMethod()
            {
                RadNumericUpDown numeric = new RadNumericUpDown();
                numeric.Value = 10;
                numeric.ValueFormat = ValueFormat.Numeric;
                numeric.NumberFormatInfo = new NumberFormatInfo() { NumberDecimalDigits = 2 };
                numeric.CustomUnit = "meters";
                //the display result is "10.00 meters"
                return numeric;
            }
            // << radnumericupdown-features-formatting-block_7-cs
        }

    }
}