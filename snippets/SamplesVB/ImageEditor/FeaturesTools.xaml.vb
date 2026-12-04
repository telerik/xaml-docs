Imports System.Windows
Imports Telerik.Windows.Media.Imaging.Tools

Namespace WpfApplication.SamplesCS.ImageEditor
    Public Partial Class FeaturesTools
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radimageeditor-features-tools-example_1_executing_a_tool_in_code-vb
            Me.radImageEditor.ExecuteTool(New BlurTool())
            ' << radimageeditor-features-tools-example_1_executing_a_tool_in_code-vb
        End Sub


    End Class
End Namespace
