
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Media
Imports System.Windows.Shapes
Imports Telerik.Windows.Media.Imaging.Commands
Imports Telerik.Windows.Media.Imaging.Tools

Namespace WpfApplication.SamplesCS.ImageEditor
    Public Partial Class FeaturesCommands
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radimageeditor-features-commands-example_2_using_an_image_editor_command_in_code-vb
            Me.radImageEditor.Commands.Open.Execute(Nothing)
            ' << radimageeditor-features-commands-example_2_using_an_image_editor_command_in_code-vb

            ' >> radimageeditor-features-commands-example_3_using_openimagecommand-vb
            Me.radImageEditor.Commands.Open.Execute("Image Files(*.BMP;*.JPG;*.GIF)|*.BMP;*.JPG;*.GIF|All files (*.*)|*.*")
            ' << radimageeditor-features-commands-example_3_using_openimagecommand-vb

            ' >> radimageeditor-features-commands-example_4_using_saveimagecommand-vb
            Me.radImageEditor.Commands.Save.Execute("Image Files(*.BMP;*.JPG;*.GIF)|*.BMP;*.JPG;*.GIF|All files (*.*)|*.*")
            ' << radimageeditor-features-commands-example_4_using_saveimagecommand-vb

            ' >> radimageeditor-features-commands-example_5_using_undocommand-vb
            Me.radImageEditor.Commands.Undo.Execute(Nothing)
            ' << radimageeditor-features-commands-example_5_using_undocommand-vb

            ' >> radimageeditor-features-commands-example_6_using_redocommand-vb
            Me.radImageEditor.Commands.Undo.Execute(Nothing)
            ' << radimageeditor-features-commands-example_6_using_redocommand-vb

            ' >> radimageeditor-features-commands-example_7_using_rotate90clockwisecommand-vb
            Me.radImageEditor.Commands.Rotate90Clockwise.Execute(Nothing)
            ' << radimageeditor-features-commands-example_7_using_rotate90clockwisecommand-vb

            ' >> radimageeditor-features-commands-example_8_using_rotate90counterclockwisecommand-vb
            Me.radImageEditor.Commands.Rotate90Counterclockwise.Execute(Nothing)
            ' << radimageeditor-features-commands-example_8_using_rotate90counterclockwisecommand-vb

            ' >> radimageeditor-features-commands-example_9_using_rotate180command-vb
            Me.radImageEditor.Commands.Rotate180.Execute(Nothing)
            ' << radimageeditor-features-commands-example_9_using_rotate180command-vb

            ' >> radimageeditor-features-commands-example_10_using_invertcolorscommand-vb
            Me.radImageEditor.Commands.InvertColors.Execute(Nothing)
            ' << radimageeditor-features-commands-example_10_using_invertcolorscommand-vb

            ' >> radimageeditor-features-commands-example_11_using_flipverticalcommand-vb
            Me.radImageEditor.Commands.FlipVertical.Execute(Nothing)
            ' << radimageeditor-features-commands-example_11_using_flipverticalcommand-vb

            ' >> radimageeditor-features-commands-example_12_using_fliphorizontalcommand-vb
            Me.radImageEditor.Commands.FlipHorizontal.Execute(Nothing)
            ' << radimageeditor-features-commands-example_12_using_fliphorizontalcommand-vb

            ' >> radimageeditor-features-commands-example_13_using_executetoolcommand-vb
            Dim tool As ITool = New BlurTool()
            Me.radImageEditor.Commands.ExecuteTool.Execute(tool)
            ' << radimageeditor-features-commands-example_13_using_executetoolcommand-vb

            ' >> radimageeditor-features-commands-example_14_using_executetoolcommand-vb
            Dim context = New FlipCommandContext(Orientation.Vertical)
            Dim newImage = ImageCommands.Flip.Execute(Me.radImageEditor.Image, context)
            Me.radImageEditor.Image = newImage
            ' << radimageeditor-features-commands-example_14_using_executetoolcommand-vb

            ' >> radimageeditor-features-commands-example_15_using_flipcommand_static_methods-vb
            Dim horizontallyFlippedImage = FlipCommand.FlipHorizontal(Me.radImageEditor.Image)
            Dim verticallyFlippedImage = FlipCommand.FlipVertical(Me.radImageEditor.Image)
            ' << radimageeditor-features-commands-example_15_using_flipcommand_static_methods-vb

            ' >> radimageeditor-features-commands-example_16_using_rotatecommand-vb
            Dim context0 = New RotateCommandContext(22, Colors.Green)
            Dim newImage0 = ImageCommands.Rotate.Execute(Me.radImageEditor.Image, context)
            Me.radImageEditor.Image = newImage
            ' << radimageeditor-features-commands-example_16_using_rotatecommand-vb

            ' >> radimageeditor-features-commands-example_17_using_contrastcommand-vb
            Dim context1 = New ContrastCommandContext(brightness:=0.25, contrast:=0.25)
            Dim newImage1 = ImageCommands.Contrast.Execute(Me.radImageEditor.Image, context)
            Me.radImageEditor.Image = newImage
            ' << radimageeditor-features-commands-example_17_using_contrastcommand-vb

            ' >> radimageeditor-features-commands-example_18_using_blurcommand-vb
            Dim context2 = New BlurCommandContext(0.5, New Size(500, 500))
            Dim newImage2 = ImageCommands.Blur.Execute(Me.radImageEditor.Image, context)
            Me.radImageEditor.Image = newImage
            ' << radimageeditor-features-commands-example_18_using_blurcommand-vb

            ' >> radimageeditor-features-commands-example_19_using_sharpencommand-vb
            Dim originalImage = Me.radImageEditor.Image
            Dim context3 = New SharpenCommandContext(0.5, New Size(originalImage.Width, originalImage.Height))
            Dim newImage3 = ImageCommands.Sharpen.Execute(originalImage, context)
            Me.radImageEditor.Image = newImage
            ' << radimageeditor-features-commands-example_19_using_sharpencommand-vb

            ' >> radimageeditor-features-commands-example_20_using_hueshiftcommand-vb
            Dim context4 = New HueShiftCommandContext(40)
            Dim newImage4 = ImageCommands.HueShift.Execute(Me.radImageEditor.Image, context)
            Me.radImageEditor.Image = newImage
            ' << radimageeditor-features-commands-example_20_using_hueshiftcommand-vb

            ' >> radimageeditor-features-commands-example_21_using_invertcolorscommand-vb
            Dim newImage5 = ImageCommands.InvertColors.Execute(Me.radImageEditor.Image, Nothing)
            Me.radImageEditor.Image = newImage
            ' << radimageeditor-features-commands-example_21_using_invertcolorscommand-vb

            ' >> radimageeditor-features-commands-example_22_using_saturationcommand-vb
            Dim context6 = New SaturationCommandContext(40)
            Dim newImage6 = ImageCommands.Saturation.Execute(Me.radImageEditor.Image, context)
            Me.radImageEditor.Image = newImage
            ' << radimageeditor-features-commands-example_22_using_saturationcommand-vb

            ' >> radimageeditor-features-commands-example_23_using_cropcommand-vb
            Dim context7 = New CropCommandContext(10, 10, 250, 250)
            Dim newImage7 = ImageCommands.Crop.Execute(Me.radImageEditor.Image, context)
            Me.radImageEditor.Image = newImage
            ' << radimageeditor-features-commands-example_23_using_cropcommand-vb

            ' >> radimageeditor-features-commands-example_24_using_resizecommand-vb
            Dim context8 = New ResizeCommandContext(250, 250)
            Dim newImage8 = ImageCommands.Resize.Execute(Me.radImageEditor.Image, context)
            Me.radImageEditor.Image = newImage
            ' << radimageeditor-features-commands-example_24_using_resizecommand-vb

            ' >> radimageeditor-features-commands-example_25_using_canvasresizecommand-vb
            Dim context9 = New CanvasResizeCommandContext(Colors.Green, HorizontalAlignment.Left, VerticalAlignment.Top, 250, 250)
            Dim newImage9 = ImageCommands.CanvasResize.Execute(Me.radImageEditor.Image, context)
            Me.radImageEditor.Image = newImage
            ' << radimageeditor-features-commands-example_25_using_canvasresizecommand-vb

            ' >> radimageeditor-features-commands-example_26_using_roundcornerscommandd-vb
            Dim context10 = New RoundCornersCommandContext(10, Colors.Green, 2, Colors.Black)
            Dim newImage10 = ImageCommands.RoundCorners.Execute(Me.radImageEditor.Image, context)
            Me.radImageEditor.Image = newImage
            ' << radimageeditor-features-commands-example_26_using_roundcornerscommandd-vb

            ' >> radimageeditor-features-commands-example_27_using_drawtextcommand-vb
            Dim context11 = New DrawTextCommandContext(16, Colors.Green, "My text", New Point(100, 100), 0)
            Dim newImage11 = ImageCommands.DrawText.Execute(Me.radImageEditor.Image, context)
            Me.radImageEditor.Image = newImage
            ' << radimageeditor-features-commands-example_27_using_drawtextcommand-vb

            ' >> radimageeditor-features-commands-example_28_using_drawcommand-vb
            Dim path = New Path()
            path.Data = New EllipseGeometry(New Point(100, 100), 10, 10)
            path.Fill = Brushes.Green
            path.Stroke = Brushes.Red
            path.StrokeThickness = 3
            Dim requiredParent = New Grid()
            requiredParent.Children.Add(path)
            Dim context12 = New DrawCommandContext(path)
            Dim newImage12 = ImageCommands.Draw.Execute(Me.radImageEditor.Image, context)
            Me.radImageEditor.Image = newImage
            ' << radimageeditor-features-commands-example_28_using_drawcommand-vb
        End Sub


    End Class
End Namespace
