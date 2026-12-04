using System;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.CardView
{
    public partial class FeaturesDatafielddescriptors : Window
    {
        public FeaturesDatafielddescriptors()
        {
            this.InitializeComponent();
        }

        // >> radcardview-features-datafielddescriptors-example_1_canceling_the_generation_of_a_descriptor_for_a_property_named_lastname-cs
        private void cardView_AutoGeneratingDataFieldDescriptor(object sender, CardViewAutoGeneratingDataFieldDescriptorEventArgs e)
        {
            if (e.DataFieldDescriptor.Header.Equals("LastName"))
            {
                e.Cancel = true;
            }
        }
        // << radcardview-features-datafielddescriptors-example_1_canceling_the_generation_of_a_descriptor_for_a_property_named_lastname-cs
    }
}