Imports System.Windows
Imports Telerik.Windows.Media.Imaging.Tools

Namespace WpfApplication.SamplesCS.ImageEditor
    Public Partial Class ToolsHowtoUseCrop
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radimageeditor-tools-howto-use-crop-example_2_executing_a_croptool-vb
            Me.ImageEditorUI.ImageEditor.ExecuteTool(New CropTool())
            ' << radimageeditor-tools-howto-use-crop-example_2_executing_a_croptool-vb

            ' >> radimageeditor-tools-howto-use-crop-example_4_set_initial_size_in_code_behind-vb
            Dim cropTool As CropTool = New CropTool()
            cropTool.InitialSize = New Size(150, 150)
            Me.ImageEditorUI.ImageEditor.ExecuteTool(cropTool)
            ' << radimageeditor-tools-howto-use-crop-example_4_set_initial_size_in_code_behind-vb

            ' >> radimageeditor-tools-howto-use-crop-example_6_set_fixed_size_in_code_behind-vb
            Dim cropTool1 As CropTool = New CropTool()
            cropTool.FixedSize = New Size(200, 100)
            Me.ImageEditorUI.ImageEditor.ExecuteTool(cropTool)
            ' << radimageeditor-tools-howto-use-crop-example_6_set_fixed_size_in_code_behind-vb

            ' >> radimageeditor-tools-howto-use-crop-example_8_set_fixed_aspect_ratio_in_code_behind-vb
            Dim cropTool2 As CropTool = New CropTool()
            cropTool.AspectRatio = 0.5
            Me.ImageEditorUI.ImageEditor.ExecuteTool(cropTool)
            ' << radimageeditor-tools-howto-use-crop-example_8_set_fixed_aspect_ratio_in_code_behind-vb
        End Sub


    End Class
End Namespace
