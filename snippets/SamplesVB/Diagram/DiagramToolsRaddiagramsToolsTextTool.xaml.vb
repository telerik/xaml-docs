Imports System.Windows

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class DiagramToolsRaddiagramsToolsTextTool
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> raddiagram-diagram-tools-raddiagrams-tools-text-tool-example_2_setting_the_activetool_property_in_code_behind-vb
            Me.xDiagram.ActiveTool = Telerik.Windows.Diagrams.Core.MouseTool.TextTool
            ' << raddiagram-diagram-tools-raddiagrams-tools-text-tool-example_2_setting_the_activetool_property_in_code_behind-vb
        End Sub


    End Class
End Namespace
