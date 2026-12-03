using System.Windows;
using System.Windows.Input;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Wizard;

namespace WpfApplication.SamplesCS.Wizard
{
    public partial class FeaturesCommands : Window
    {
        public FeaturesCommands()
        {
            this.InitializeComponent();
        }
        RadWizard wizard;

        // >> radwizard-features-commands-block_4-cs
        private void RadButton_Click(object sender, RoutedEventArgs e)
        {
            var moveCurrentToNextCommand = RadWizardCommands.MoveCurrentToNext as RoutedUICommand;
            moveCurrentToNextCommand.Execute(null, this.wizard);
        }
        // << radwizard-features-commands-block_4-cs


    }

    // >> radwizard-features-commands-block_5-cs
    public class CustomCommandProvider : WizardCommandProvider
    {
        public CustomCommandProvider() : base(null)
        {
        }

        public CustomCommandProvider(RadWizard wizard) : base(wizard)
        {
        }

        protected override void Finish()
        {
            if (MessageBox.Show("Are you sure?", "Question", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.No)
            {
                // prevent finish
            }
            else
            {
                base.Finish();
            }

        }
    }
    // << radwizard-features-commands-block_5-cs

}