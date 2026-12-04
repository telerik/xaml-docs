using System;
using System.ComponentModel.DataAnnotations;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Data.CardView;
using static WpfApplication.SamplesCS.CardView.FeaturesFilteringWindow;

namespace WpfApplication.SamplesCS.CardView
{
    public partial class FeaturesValidation : Window
    {
        public FeaturesValidation()
        {
            this.InitializeComponent();
        }

        // >> radcardview-features-validation-example_1_validating_a_data_field-cs
        private void RadCardView_CardDataFieldValidating(object sender, CardDataFieldValidatingEventArgs e)
        {
            if (e.DataField.DataMemberBinding.Path.Path == "Number")
            {
                var dataItem = (CardInfo)e.DataField.Item;
                if (dataItem.Number < 0)
                {
                    e.IsValid = false;
                }
            }
        }
        // << radcardview-features-validation-example_1_validating_a_data_field-cs

        // >> radcardview-features-validation-example_2_implementing_validation_logic_in_the_view_model-cs
        private int number;
        public int Number
        {
            get { return number; }
            set
            {
                if (value < 0)
                {
                    throw new ValidationException("Positive number required.");
                }
                else
                {
                    number = value;
                }
            }
        }
        // << radcardview-features-validation-example_2_implementing_validation_logic_in_the_view_model-cs


    }
    class MyClass
    {

        // >> radcardview-features-validation-example_4_using_data_annotations_in_the_view_model-cs
        private int number;

        [Range(0, int.MaxValue, ErrorMessage = "Positive number required.")]
        public int Number
        {
            get { return number; }
            set { number = value; }
        }
        // << radcardview-features-validation-example_4_using_data_annotations_in_the_view_model-cs

    }
}