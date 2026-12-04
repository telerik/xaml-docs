using Telerik.Windows.Controls;
using System;
using System.Collections.ObjectModel;
using System.Windows;

namespace WpfApplication.SamplesCS.Calculator
{
    public partial class Calculatorpicker : Window
    {
        public Calculatorpicker()
        {
            this.InitializeComponent();
            // >> radcalculator-calculatorpicker-opening_the_drop_down_content_in_code-cs
            this.calculatorPicker.IsDropDownOpen = true;
            // << radcalculator-calculatorpicker-opening_the_drop_down_content_in_code-cs
        }



        // >> radcalculator-calculatorpicker-defining_a_model_for_the_radgridview_rows-cs
        public class RowInfo
        {
            public string Name { get; set; }
            public double Value { get; set; }
        }
        // << radcalculator-calculatorpicker-defining_a_model_for_the_radgridview_rows-cs

        // >> radcalculator-calculatorpicker-populating_the_data_source-cs
        public void Example()
        {
            InitializeComponent();
            var source = new ObservableCollection<RowInfo>();
            for (int i = 0; i < 10; i++)
            {
                source.Add(new RowInfo() { Name = "Item " + i, Value = 5 });
            }
            DataContext = source;
        }
        // << radcalculator-calculatorpicker-populating_the_data_source-cs
    }
}