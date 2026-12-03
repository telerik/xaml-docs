using System;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Data.CardView;
using Telerik.Windows.Data;

namespace WpfApplication.SamplesCS.CardView
{
    public partial class AppearanceCustomizingFilteringControl : Window
    {
        public AppearanceCustomizingFilteringControl()
        {
            this.InitializeComponent();
            // >> radcardview-appearance-customizing-filtering-control-example_7_setting_the_custom_filteringcontrol-cs
            var descriptor = this.cardView.DataFieldDescriptors[0];
            descriptor.FilteringControl = new CustomFilteringControl(descriptor);

            // << radcardview-appearance-customizing-filtering-control-example_7_setting_the_custom_filteringcontrol-cs
        }

        // >> radcardview-appearance-customizing-filtering-control-example_6_creating_custom_filteringcontrol_and_changing_few_of_the_default_settings-cs
        public class CustomFilteringControl : FilteringControl
        {
            public CustomFilteringControl(CardDataFieldDescriptor cardDataFieldDescriptor)
                : base(cardDataFieldDescriptor)
            {
            }

            public override void Prepare(CardDataFieldDescriptor cardDataFieldDescriptorToPrepare)
            {
                base.Prepare(cardDataFieldDescriptorToPrepare);
                var viewModel = (FilteringViewModel)this.DataContext;
                viewModel.FieldFilterLogicalOperator = FilterCompositionLogicalOperator.Or;
                viewModel.Filter1.Operator = FilterOperator.Contains;
                viewModel.Filter1.Value = "1";
                viewModel.SelectAll = true;
            }
        }
        // << radcardview-appearance-customizing-filtering-control-example_6_creating_custom_filteringcontrol_and_changing_few_of_the_default_settings-cs




    }
}