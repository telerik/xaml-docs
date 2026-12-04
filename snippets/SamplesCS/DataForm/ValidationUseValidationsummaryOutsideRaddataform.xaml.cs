
using System.Windows;
using Telerik.Windows.Controls.Data;

namespace WpfApplication.SamplesCS.DataForm
{
    public partial class ValidationUseValidationsummaryOutsideRaddataform : Window
    {
        public ValidationUseValidationsummaryOutsideRaddataform()
        {
            this.InitializeComponent();
        }

        // >> raddataform-validation-use-validationsummary-outside-raddataform-example_2_handling_radgridview_s_rowvalidating_event-cs
        private void RadGridView_RowValidating(object sender, Telerik.Windows.Controls.GridViewRowValidatingEventArgs e)
        {
            this.ValidationSummary.Errors.Clear();

            var club = e.Row.DataContext as Club;
            if (string.IsNullOrEmpty(club.Name) || club.Name.Length < 5)
            {
                this.ValidationSummary.Errors.Add(new ErrorInfo()
                {
                    SourceFieldDisplayName = "Name",
                    ErrorContent = "Name is required and must be at least five characters!"
                });
                e.IsValid = false;
            }

            if (club.StadiumCapacity < 0)
            {
                this.ValidationSummary.Errors.Add(new ErrorInfo()
                {
                    SourceFieldDisplayName = "StadiumCapacity",
                    ErrorContent = "StadiumCapacity must be positive!"
                });
                e.IsValid = false;
            }
        }
        // << raddataform-validation-use-validationsummary-outside-raddataform-example_2_handling_radgridview_s_rowvalidating_event-cs
    }
    class Club
    {
        public string Name { get; set; }
        public int StadiumCapacity { get; set; }
    }

}