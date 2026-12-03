using Telerik.Windows.Controls;
using System;
using System.Windows;

namespace WpfApplication.SamplesCS.DateTimePicker
{
    public partial class FeaturesSelection : Window
    {
        public FeaturesSelection()
        {
            this.InitializeComponent();
        }

        private void Block2Method()
        {
            // >> raddatetimepicker-features-selection-block_2-cs
            this.radDateTimePicker.SelectedValue = new DateTime(2010, 1, 5, 10, 0, 0);
            // << raddatetimepicker-features-selection-block_2-cs
        }
    }
}