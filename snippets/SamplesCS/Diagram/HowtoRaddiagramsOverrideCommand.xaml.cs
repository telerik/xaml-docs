using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Input;
using Telerik.Windows.Controls.Diagrams;
using System.Linq;
using Telerik.Windows.Diagrams.Core;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class HowtoRaddiagramsOverrideCommand : Window
    {
        public HowtoRaddiagramsOverrideCommand()
        {
            this.InitializeComponent();
        }

        // >> raddiagram-howto-raddiagrams-override-command-example_1_defining_commandbinding-cs
        static void MainPage()
        {
            var commandBinding = new CommandBinding(
                      DiagramCommands.Delete,
                      OnDiagramDeleteCommandExecute,
                      OnDiagramDeleteCommandCanExecute);
            CommandManager.RegisterClassCommandBinding(typeof(RadDiagram), commandBinding);
        }
        // << raddiagram-howto-raddiagrams-override-command-example_1_defining_commandbinding-cs

        // >> raddiagram-howto-raddiagrams-override-command-example_2_implementing_oncanexecute-cs
        static void OnDiagramDeleteCommandCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            // Here you can implement additional logic that decides whether the command should be executed or not
            e.CanExecute = true;
            e.Handled = true;
        }
        // << raddiagram-howto-raddiagrams-override-command-example_2_implementing_oncanexecute-cs

        // >> raddiagram-howto-raddiagrams-override-command-example_3_implementing_onexecute-cs
        static void OnDiagramDeleteCommandExecute(object sender, ExecutedRoutedEventArgs e)
        {
            var diagram = (RadDiagram)sender;
            while (diagram.SelectedItems.Count() > 0)
            {
                var item = diagram.SelectedItems.ElementAt(diagram.SelectedItems.Count() - 1);
                if (item is RadDiagramContainerShape)
                {
                    RemoveContainerShapeChildren(diagram, (RadDiagramContainerShape)item);
                }
                diagram.Items.Remove(item);
            }
        }

        static void RemoveContainerShapeChildren(RadDiagram diagram, RadDiagramContainerShape container)
        {
            while (container.Items.Count > 0)
            {
                diagram.Items.Remove(container.Items[container.Items.Count - 1]);
            }
        }
        // << raddiagram-howto-raddiagrams-override-command-example_3_implementing_onexecute-cs

        // >> raddiagram-howto-raddiagrams-override-command-example_4_implementing_command_execute_handler-cs
        private void RadDiagram_CommandExecuted(object sender, Telerik.Windows.Controls.Diagrams.CommandRoutedEventArgs e)
        {
            if (e.ExecuteAction == ExecuteAction.Execute && e.Command.Name == "Cut Items")
            {
                // Execute any additional logic when the Cut action is performed. For example, show a message that tells the shape is added to the clipboard.
            }
        }
        // << raddiagram-howto-raddiagrams-override-command-example_4_implementing_command_execute_handler-cs
    }
}