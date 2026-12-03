using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.NumericUpDown
{
    public partial class Events : Window
    {
        public Events()
        {
            this.InitializeComponent();
        }

        // >> radnumericupdown-events-block_1-cs
        private void NumericUpDown_ValueChanged(object sender, RadRangeBaseValueChangedEventArgs e)
        {
            MessageBox.Show("New value is: " + e.NewValue + "\nOld value was: " + e.OldValue);
        }
        // << radnumericupdown-events-block_1-cs

    }
}