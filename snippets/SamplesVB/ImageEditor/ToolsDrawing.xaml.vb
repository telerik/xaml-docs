Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Windows.Media.Imaging.Tools

Namespace WpfApplication.SamplesCS.ImageEditor
    Public Partial Class ToolsDrawing
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radimageeditor-tools-drawing-example_2_customize_drawtool-vb
            Dim drawTool As DrawTool = New DrawTool()
            drawTool.DefaultBrushColor = Colors.Blue
            drawTool.DefaultBrushSize = 5
            ' << radimageeditor-tools-drawing-example_2_customize_drawtool-vb
        End Sub

    End Class
End Namespace
