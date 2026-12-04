using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class DiagramToolsRaddiagramsToolsTextTool : Window
    {
        public DiagramToolsRaddiagramsToolsTextTool()
        {
            this.InitializeComponent();
            // >> raddiagram-diagram-tools-raddiagrams-tools-text-tool-example_2_setting_the_activetool_property_in_code_behind-cs
            xDiagram.ActiveTool = Telerik.Windows.Diagrams.Core.MouseTool.TextTool;
            // << raddiagram-diagram-tools-raddiagrams-tools-text-tool-example_2_setting_the_activetool_property_in_code_behind-cs
        }


    }
}