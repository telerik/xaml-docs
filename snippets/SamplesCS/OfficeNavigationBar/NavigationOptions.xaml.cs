using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Input;

namespace WpfApplication.SamplesCS.OfficeNavigationBar
{
    public partial class NavigationOptions : Window
    {
        private RadOfficeNavigationBar radOfficeNavigationBar = new RadOfficeNavigationBar();

        public NavigationOptions()
        {
            this.InitializeComponent();
        }

        private void Block1Method()
        {
            // >> radofficenavigationbar-navigation-options-block_1-cs
            ICommand resetCommand = radOfficeNavigationBar.OfficeNavigationBarDialogViewModel.ResetCommand;
            resetCommand.Execute(null);
            // << radofficenavigationbar-navigation-options-block_1-cs
        }

    }
}