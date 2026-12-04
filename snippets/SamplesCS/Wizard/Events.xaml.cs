using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Wizard;
using System.Windows;

namespace WpfApplication.SamplesCS.Wizard
{
    public partial class Events : Window
    {
        public Events()
        {
            this.InitializeComponent();
        }

        // >> radwizard-events-block_1-cs
        private void wizard_SelectionChanging(object sender, SelectedPageChangingEventArgs e)
        {
            var cancel = e.Cancel;
            var selectionDirection = e.Direction;
            var newPage = e.NewPage;
            var oldPage = e.OldPage;
        }
        // << radwizard-events-block_1-cs

        // >> radwizard-events-block_2-cs
        private void wizard_SelectionChanged(object sender, SelectedPageChangedEventArgs e)
        {
            var selectionDirection = e.Direction;
            var newPage = e.NewPage;
            var oldPage = e.OldPage;
        }
        // << radwizard-events-block_2-cs

        // >> radwizard-events-block_3-cs
        private void wizard_Previous(object sender, NavigationButtonsEventArgs e)
        {
            var selectedPageIndex = e.SelectedPageIndex;
        }

        private void wizard_Next(object sender, NavigationButtonsEventArgs e)
        {
            var selectedPageIndex = e.SelectedPageIndex;
        }

        private void wizard_Finish(object sender, NavigationButtonsEventArgs e)
        {
            var selectedPageIndex = e.SelectedPageIndex;
        }

        private void wizard_Help(object sender, NavigationButtonsEventArgs e)
        {
            var selectedPageIndex = e.SelectedPageIndex;
        }

        private void wizard_Cancel(object sender, NavigationButtonsEventArgs e)
        {
            var selectedPageIndex = e.SelectedPageIndex;
        }
        // << radwizard-events-block_3-cs

        // >> radwizard-events-block_4-cs
        private void wizard_Completing(object sender, WizardCompletingEventArgs e)
        {
            var cancel = e.Cancel;
            var action = e.Action;
            var selectedPage = e.SelectedPage;
        }
        // << radwizard-events-block_4-cs

        // >> radwizard-events-block_5-cs
        private void wizard_Completed(object sender, WizardCompletedEventArgs e)
        {
            var action = e.Action;
            var selectedPage = e.SelectedPage;
        }
        // << radwizard-events-block_5-cs

    }
}