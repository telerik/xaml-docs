using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.ComponentModel.DataAnnotations;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class FeaturesManagingDataValidation : Window
    {
        public FeaturesManagingDataValidation()
        {
            this.InitializeComponent();
        }

        // >> radgridview-features-managing-data-validation-example_3_add_custom_logic_in_the_code_behind-cs
        private void radGridView_CellValidating(object sender, Telerik.Windows.Controls.GridViewCellValidatingEventArgs e)
        {
            if (e.Cell.Column.UniqueName == "OrderNO")
            {
                if (e.NewValue.ToString().Length < 5)
                {
                    e.IsValid = false;
                    e.ErrorMessage = "OrderNO must be longer than five characters.";
                }
            }
        }
        // << radgridview-features-managing-data-validation-example_3_add_custom_logic_in_the_code_behind-cs

        // >> radgridview-features-managing-data-validation-example_4_set_validation_on_a_property_level-cs
        public class Order
        {
            private string orderNo;
            public string OrderNO
            {
                get
                {
                    return this.orderNo;
                }
                set
                {
                    if (value.Length < 5)
                    {
                        throw new Exception("OrderNo should be longer than 5 characters.");
                    }
                    this.orderNo = value;
                }
            }

            public int Total { get; internal set; }
        }
        // << radgridview-features-managing-data-validation-example_4_set_validation_on_a_property_level-cs

        // >> radgridview-features-managing-data-validation-example_6_apply_custom_logic_in_the_rowvalidating_event-cs
        private void radGridView_RowValidating(object sender, Telerik.Windows.Controls.GridViewRowValidatingEventArgs e)
        {

            Order order = e.Row.DataContext as Order;
            if (String.IsNullOrEmpty(order.OrderNO) || order.OrderNO.Length < 5)
            {
                GridViewCellValidationResult validationResult = new GridViewCellValidationResult();
                validationResult.PropertyName = "OrderNO";
                validationResult.ErrorMessage = "OrderNO is required and must be at least five characters";
                e.ValidationResults.Add(validationResult);
                e.IsValid = false;
            }

            if (order.Total < 0)
            {
                GridViewCellValidationResult validationResult = new GridViewCellValidationResult();
                validationResult.PropertyName = "Total";
                validationResult.ErrorMessage = "Total must be positive";
                e.ValidationResults.Add(validationResult);
                e.IsValid = false;
            }
        }
        // << radgridview-features-managing-data-validation-example_6_apply_custom_logic_in_the_rowvalidating_event-cs

        private string orderNo;

        // >> radgridview-features-managing-data-validation-example_7_set_validation_through_data_dataannotations-cs
        [Required]
        public string OrderNO
        {
            get
            {
                return this.orderNo;
            }
            set
            {
                ValidationContext validationContext = new ValidationContext(this, null, null);
                validationContext.MemberName = "OrderNO";
                Validator.ValidateProperty(value, validationContext);
                this.orderNo = value;
            }
        }
        // << radgridview-features-managing-data-validation-example_7_set_validation_through_data_dataannotations-cs

       
    }
}