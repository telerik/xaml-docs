using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Data;
using System.Windows.Controls;
using System;

namespace WpfApplication.SamplesCS.DataForm
{
    public partial class GettingStartedDefiningCustomDatafields : Window
    {
        public GettingStartedDefiningCustomDatafields()
        {
            this.InitializeComponent();
        }
    }

    public class InvertedBooleanConverter : IValueConverter
    {
        public object Convert(object value, System.Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return !(bool)value;
        }
        public object ConvertBack(object value, System.Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return !(bool)value;
        }
    }

    // >> raddataform-getting-started-defining-custom-datafields-example_1_creating_the_dataformnumericupdownfield_class-cs
    public class DataFormNumericUpDownField : DataFormDataField
    {
        protected override DependencyProperty GetControlBindingProperty()
        {
            return RadNumericUpDown.ValueProperty;
        }
        protected override Control GetControl()
        {
            DependencyProperty dependencyProperty = this.GetControlBindingProperty();
            RadNumericUpDown numericUpDown = new RadNumericUpDown();
            if (this.DataMemberBinding != null)
            {
                var binding = this.DataMemberBinding;
                numericUpDown.SetBinding(dependencyProperty, binding);
            }
            numericUpDown.SetBinding(RadNumericUpDown.IsEnabledProperty, new Binding("IsReadOnly") { Source = this, Converter = new InvertedBooleanConverter() });
            return numericUpDown;
        }
    }
    // << raddataform-getting-started-defining-custom-datafields-example_1_creating_the_dataformnumericupdownfield_class-cs

    public partial class GettingStartedDefiningCustomDatafields
    {
        // >> raddataform-getting-started-defining-custom-datafields-example_3_handling_the_autogeneratingfield_event-cs
        private void RadDataForm_AutoGeneratingField(object sender, Telerik.Windows.Controls.Data.DataForm.AutoGeneratingFieldEventArgs e)
        {
            if (e.DataField.Label.Equals("Number"))
            {
                e.DataField = new DataFormNumericUpDownField() { Label = e.DataField.Label, DataMemberBinding = e.DataField.DataMemberBinding };
            }
        }
        // << raddataform-getting-started-defining-custom-datafields-example_3_handling_the_autogeneratingfield_event-cs
    }
}