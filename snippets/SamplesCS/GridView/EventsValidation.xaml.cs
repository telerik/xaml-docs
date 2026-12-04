using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class EventsValidation : Window
    {
        private RadGridView radGridView;

        public EventsValidation()
        {
            this.InitializeComponent();

            // >> radgridview-events-validation-block_2-cs
            this.radGridView.CellValidating += radGridView_CellValidating;
            // << radgridview-events-validation-block_2-cs

            // >> radgridview-events-validation-block_5-cs
            this.radGridView.CellValidated += radGridView_CellValidated;
            // << radgridview-events-validation-block_5-cs

            // >> radgridview-events-validation-block_7-cs
            this.radGridView.RowValidating += radGridView_RowValidating;
            // << radgridview-events-validation-block_7-cs

            // >> radgridview-events-validation-block_11-cs
            this.radGridView.RowValidated += radGridView_RowValidated;
            // << radgridview-events-validation-block_11-cs
        }

        private void radGridView_RowValidated(object sender, GridViewRowValidatedEventArgs e)
        {
            throw new System.NotImplementedException();
        }

        private void radGridView_CellValidated(object sender, GridViewCellValidatedEventArgs e)
        {
            throw new System.NotImplementedException();
        }

        // >> radgridview-events-validation-block_3-cs
        private void radGridView_CellValidating(object sender, GridViewCellValidatingEventArgs e)
        {
            if (e.Cell.Column.UniqueName == "CountryId")
            {
                int newValue = int.Parse(e.NewValue.ToString());
                if (newValue < 0 || newValue > 12)
                {
                    e.IsValid = false;
                    e.ErrorMessage = "The entered value must be between 0 and 12";
                }
            }
        }
        // << radgridview-events-validation-block_3-cs

        // >> radgridview-events-validation-block_8-cs
        private void radGridView_RowValidating(object sender, GridViewRowValidatingEventArgs e)
        {
            e.IsValid = false;
        }
        // << radgridview-events-validation-block_8-cs

        // >> radgridview-events-validation-block_9-cs
        private void radGridView_RowValidating1(object sender, GridViewRowValidatingEventArgs e)
        {
            if (e.EditOperationType == Telerik.Windows.Controls.GridView.GridViewEditOperationType.None)
            {
                return;
            }
            else
            {
                // execute the validation
            }
        }
        // << radgridview-events-validation-block_9-cs

       
    }
}