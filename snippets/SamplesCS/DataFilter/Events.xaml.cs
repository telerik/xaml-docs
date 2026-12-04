using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Data.DataFilter;
using System.Collections.Generic;

namespace WpfApplication.SamplesCS.DataFilter
{
    public partial class Events : Window
    {
        public Events()
        {
            this.InitializeComponent();
        }

        // >> raddatafilter-events-example_1_cancel_the_creation_of_a_property_definition-cs
        private void radDataFilter_AutoGeneratingItemPropertyDefinition(object sender, Telerik.Windows.Controls.Data.DataFilter.DataFilterAutoGeneratingItemPropertyDefinitionEventArgs e)
        {
            if (e.ItemPropertyDefinition.PropertyType == typeof(string))
            {
                e.Cancel = true;
            }
        }
        // << raddatafilter-events-example_1_cancel_the_creation_of_a_property_definition-cs

        // >> raddatafilter-events-example_2_configure_the_generated_editor-cs
        private void radDataFilter_EditorCreated(object sender, EditorCreatedEventArgs e)
        {
            switch (e.ItemPropertyDefinition.PropertyName)
            {
                case "Title":
                    ((RadComboBox)e.Editor).ItemsSource = this.GetTitles();
                    break;
            }
        }
        // << raddatafilter-events-example_2_configure_the_generated_editor-cs
        public List<string> GetTitles()
        {
            return new List<string>() { "Mr.", "Mrs.", "Ms.", "Dr." };
        }
        // >> raddatafilter-events-example_3_configure_the_filter_operators-cs
        private void radDataFilter_FilterOperatorsLoading(object sender, Telerik.Windows.Controls.Data.DataFilter.FilterOperatorsLoadingEventArgs e)
        {
            if (e.ItemPropertyDefinition.PropertyType == typeof(int))
            {
                e.AvailableOperators.Remove(Telerik.Windows.Data.FilterOperator.IsNull);
                e.AvailableOperators.Remove(Telerik.Windows.Data.FilterOperator.IsNotNull);
                e.DefaultOperator = Telerik.Windows.Data.FilterOperator.IsGreaterThanOrEqualTo;
            }
        }
        // << raddatafilter-events-example_3_configure_the_filter_operators-cs
    }
}