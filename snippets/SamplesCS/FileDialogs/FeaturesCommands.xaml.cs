using Telerik.Windows.Controls;
using Telerik.Windows.Controls.FileDialogs;
using System.Windows;
using System.Windows.Input;

namespace WpfApplication.SamplesCS.FileDialogs
{
    public partial class FeaturesCommands : Window
    {
        public FeaturesCommands()
        {
            this.InitializeComponent();
        }

        private void Example1Method()
        {
            // >> radfiledialogs-features-commands-example_1_executing_a_command_in_code-cs
            RoutedUICommand command = (RoutedUICommand)FileDialogsCommands.Delete;
            command.Execute(this.explorerControl, this.explorerControl);
            // << radfiledialogs-features-commands-example_1_executing_a_command_in_code-cs
        }

        // >> radfiledialogs-features-commands-example_3_canceling_delete_command_in_explorercontrol-cs
        private void ExplorerControl_PreviewKeyDown(object sender, KeyEventArgs args)
        {
            if (args.Key == Key.Delete)
            {
                args.Handled = true;
            }
        }
        // << radfiledialogs-features-commands-example_3_canceling_delete_command_in_explorercontrol-cs
    }
}