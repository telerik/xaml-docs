using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RibbonView
{
    public partial class FeaturesHelpButton : Window
    {
        public FeaturesHelpButton()
        {
            this.InitializeComponent();
        }

        // >> radribbonview-features-help-button-block_5-cs
        public partial class MainWindow : Window
        {
            public void SetDataContext()
            {
                OpenHelpPageCommand = new DelegateCommand(ExecuteCommandHandler, CanExecuteCommandHandler);
                this.DataContext = OpenHelpPageCommand;
            }

            public DelegateCommand OpenHelpPageCommand { get; set; }

            private bool CanExecuteCommandHandler(object obj)
            {
                // Implement logic that checks if the button command can be executed 
                return true;
            }

            private void ExecuteCommandHandler(object obj)
            {
                // Implement the logic that should be executed when the button is clicked 
                MessageBox.Show("Help Command Executed");
            }
        }
        // << radribbonview-features-help-button-block_5-cs

    }
}