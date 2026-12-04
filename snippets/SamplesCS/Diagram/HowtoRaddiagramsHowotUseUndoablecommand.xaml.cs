using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Diagrams.Core;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class HowtoRaddiagramsHowotUseUndoablecommand : Window
    {
        public HowtoRaddiagramsHowotUseUndoablecommand()
        {
            this.InitializeComponent();
        }

        private RadDiagram radDiagram;

        private void ExecuteUndoableCommand()
        {
            // >> raddiagram-howto-raddiagrams-howot-use-undoablecommand-example_1_executing_command-cs
            UndoRedoService service = radDiagram.ServiceLocator.GetService<IUndoRedoService>() as UndoRedoService;
            UndoableDelegateCommand undoableCommand = new UndoableDelegateCommand("MyUndoableCommand",
                (o) =>
                {
                    // set the new status
                },
                (o) =>
                {
                    // set the previous status
                });
            service.ExecuteCommand(undoableCommand);
            // << raddiagram-howto-raddiagrams-howot-use-undoablecommand-example_1_executing_command-cs
        }

        // >> raddiagram-howto-raddiagrams-howot-use-undoablecommand-example_3_setting_a_property_of_raddiagramshape_using_a_command-cs
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            UndoRedoService service = diagram.ServiceLocator.GetService<IUndoRedoService>() as UndoRedoService;
            UndoableDelegateCommand undoableCommand = new UndoableDelegateCommand("ChangeRotatonAngleCommand",
                (o) =>
                {
                    this.shape.RotationAngle += 45;
                },
                (o) =>
                {
                    this.shape.RotationAngle -= 45;
                });
            service.ExecuteCommand(undoableCommand);
        }
        // << raddiagram-howto-raddiagrams-howot-use-undoablecommand-example_3_setting_a_property_of_raddiagramshape_using_a_command-cs
    }
}