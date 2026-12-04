using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Input;
using Telerik.Windows.Controls.Diagrams;
using Telerik.Windows.Controls.Diagrams.Extensions;
using Telerik.Windows.Diagrams.Core;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class HowtoHowtoSerializeViewport : Window
    {

        public HowtoHowtoSerializeViewport()
        {
            this.InitializeComponent();
        }


        public partial class MainWindow : Window
        {
            RadDiagram radDiagram;
            // >> raddiagram-howto-howto-serialize-viewport-example_2_code_behind_logic-cs
            private FileManager fileManager;
            private static double savedZoomFactor;
            private static Point savedDiagramPosition;

            static MainWindow()
            {
                var saveBinding = new CommandBinding(DiagramCommands.Save, ExecuteSave, CanExecutedSave);
                var openBinding = new CommandBinding(DiagramCommands.Open, ExecuteOpen);

                CommandManager.RegisterClassCommandBinding(typeof(MainWindow), saveBinding);
                CommandManager.RegisterClassCommandBinding(typeof(MainWindow), openBinding);
            }

            public MainWindow()
            {
                this.fileManager = new FileManager(this.radDiagram);
                this.radDiagram.MetadataSerialized += Diagram_MetadataSerialized;
                this.radDiagram.MetadataDeserialized += Diagram_MetadataDeserialized;
            }

            private void Diagram_MetadataDeserialized(object sender, DiagramSerializationRoutedEventArgs e)
            {
                var topLeft = e.SerializationInfo["viewPortTopLeft"];
                if (topLeft != null)
                {
                    savedDiagramPosition = Utils.ToPoint((string)topLeft).Value;
                    savedZoomFactor = double.Parse((string)e.SerializationInfo["Zoom"]);
                }
            }

            private void Diagram_MetadataSerialized(object sender, DiagramSerializationRoutedEventArgs e)
            {
                e.SerializationInfo["viewPortTopLeft"] = this.radDiagram.Viewport.TopLeft.ToInvariant();
            }

            private static void ExecuteOpen(object sender, ExecutedRoutedEventArgs e)
            {
                var owner = sender as MainWindow;
                if (owner != null)
                {
                    owner.radDiagram.Clear();
                    owner.fileManager.LoadFromFile();

                    owner.radDiagram.BringIntoView(savedDiagramPosition, savedZoomFactor);
                }
            }

            private static void CanExecutedSave(object sender, CanExecuteRoutedEventArgs e)
            {
                var owner = sender as MainWindow;
                e.CanExecute = owner != null && owner.radDiagram != null && owner.radDiagram.Items.Count > 0;
            }

            private static void ExecuteSave(object sender, ExecutedRoutedEventArgs e)
            {
                var owner = sender as MainWindow;
                if (owner != null)
                    owner.fileManager.SaveToFile();
            }
            // << raddiagram-howto-howto-serialize-viewport-example_2_code_behind_logic-cs
        }

    }
}