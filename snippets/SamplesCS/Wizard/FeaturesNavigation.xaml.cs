using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Wizard
{
    public partial class FeaturesNavigation : Window
    {
        public FeaturesNavigation()
        {
            this.InitializeComponent();
        }

        private WizardPage page2 = new WizardPage();
        private WizardPage page3 = new WizardPage();

        // >> radwizard-features-navigation-block_1-cs
        private void RadWizard_SelectionChanged(object sender, SelectedPageChangedEventArgs e)
        {
            if (e.NewPage == this.page2)
            {
                ((RadWizard)sender).SelectedPage = this.page3;
            }
        }
        // << radwizard-features-navigation-block_1-cs

        // >> radwizard-features-navigation-block_3-cs
        private void RadWizard_Finish(object sender, NavigationButtonsEventArgs e)
        {
            ((RadWizard)sender).SelectedPageIndex = 0;
        }
        // << radwizard-features-navigation-block_3-cs

    }
}