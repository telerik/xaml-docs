using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.DataForm
{
    public partial class GettingStartedCustomizedFields : Window
    {
        public GettingStartedCustomizedFields()
        {
            this.InitializeComponent();
        }

        private void DisableAutoGenerateFields()
        {
            // >> raddataform-getting-started-customized-fields-example_1_disabling_the_autogeneration_of_fields-cs
            this.DataForm1.AutoGenerateFields = false;
            // << raddataform-getting-started-customized-fields-example_1_disabling_the_autogeneration_of_fields-cs
        }
    }
}