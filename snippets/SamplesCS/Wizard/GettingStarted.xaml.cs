using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Wizard
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
        }

        void SetupWizard()
        {
            // >> radwizard-getting-started-block_2-cs
            RadWizard wizard = new RadWizard();
            // << radwizard-getting-started-block_2-cs

            // >> radwizard-getting-started-block_5-cs
            wizard.WizardPages.Add(new WizardPage() { Content = "My Wizard Page Content" });
            // << radwizard-getting-started-block_5-cs

        }
    }
}