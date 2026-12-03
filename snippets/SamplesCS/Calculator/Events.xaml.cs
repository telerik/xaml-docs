using Telerik.Windows.Controls;
using System;
using System.Windows;

namespace WpfApplication.SamplesCS.Calculator
{
    public partial class Events : Window
    {
        public Events()
        {
            this.InitializeComponent();
        }

        // >> radcalculator-events-block_1-cs
        private void RadCalculator_ValueChanged(object sender, Telerik.Windows.Controls.Calculator.ValueChangedEventArgs e)
        {
            decimal oldValue = e.OldValue;
            decimal newValue = e.NewValue;
        }
        // << radcalculator-events-block_1-cs
    }
}