using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.DataForm
{
    public partial class FeaturesAutoCommit : Window
    {
        public FeaturesAutoCommit()
        {
            this.InitializeComponent();
        }

        private void EnableAutoCommit()
        {
            // >> raddataform-features-auto-commit-block_2-cs
            this.radDataForm.AutoCommit = true;
            // << raddataform-features-auto-commit-block_2-cs
        }

        private void DisableAutoCommit()
        {
            // >> raddataform-features-auto-commit-block_4-cs
            this.radDataForm.AutoCommit = false;
            // << raddataform-features-auto-commit-block_4-cs
        }
    }
}