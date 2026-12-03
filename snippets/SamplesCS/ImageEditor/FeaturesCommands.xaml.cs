
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Telerik.Windows.Controls;
using Telerik.Windows.Media.Imaging;
using Telerik.Windows.Media.Imaging.Commands;
using Telerik.Windows.Media.Imaging.Tools;

namespace WpfApplication.SamplesCS.ImageEditor
{
    public partial class FeaturesCommands : Window
    {
        public FeaturesCommands()
        {
            this.InitializeComponent();
            // >> radimageeditor-features-commands-example_2_using_an_image_editor_command_in_code-cs
            this.radImageEditor.Commands.Open.Execute(null);
            // << radimageeditor-features-commands-example_2_using_an_image_editor_command_in_code-cs

            // >> radimageeditor-features-commands-example_3_using_openimagecommand-cs
            this.radImageEditor.Commands.Open.Execute("Image Files(*.BMP;*.JPG;*.GIF)|*.BMP;*.JPG;*.GIF|All files (*.*)|*.*");
            // << radimageeditor-features-commands-example_3_using_openimagecommand-cs

            // >> radimageeditor-features-commands-example_4_using_saveimagecommand-cs
            this.radImageEditor.Commands.Save.Execute("Image Files(*.BMP;*.JPG;*.GIF)|*.BMP;*.JPG;*.GIF|All files (*.*)|*.*");
            // << radimageeditor-features-commands-example_4_using_saveimagecommand-cs

            // >> radimageeditor-features-commands-example_5_using_undocommand-cs
            this.radImageEditor.Commands.Undo.Execute(null);
            // << radimageeditor-features-commands-example_5_using_undocommand-cs

            // >> radimageeditor-features-commands-example_6_using_redocommand-cs
            this.radImageEditor.Commands.Undo.Execute(null);
            // << radimageeditor-features-commands-example_6_using_redocommand-cs

            // >> radimageeditor-features-commands-example_7_using_rotate90clockwisecommand-cs
            this.radImageEditor.Commands.Rotate90Clockwise.Execute(null);
            // << radimageeditor-features-commands-example_7_using_rotate90clockwisecommand-cs

            // >> radimageeditor-features-commands-example_8_using_rotate90counterclockwisecommand-cs
            this.radImageEditor.Commands.Rotate90Counterclockwise.Execute(null);
            // << radimageeditor-features-commands-example_8_using_rotate90counterclockwisecommand-cs

            // >> radimageeditor-features-commands-example_9_using_rotate180command-cs
            this.radImageEditor.Commands.Rotate180.Execute(null);
            // << radimageeditor-features-commands-example_9_using_rotate180command-cs

            // >> radimageeditor-features-commands-example_10_using_invertcolorscommand-cs
            this.radImageEditor.Commands.InvertColors.Execute(null);
            // << radimageeditor-features-commands-example_10_using_invertcolorscommand-cs

            // >> radimageeditor-features-commands-example_11_using_flipverticalcommand-cs
            this.radImageEditor.Commands.FlipVertical.Execute(null);
            // << radimageeditor-features-commands-example_11_using_flipverticalcommand-cs

            // >> radimageeditor-features-commands-example_12_using_fliphorizontalcommand-cs
            this.radImageEditor.Commands.FlipHorizontal.Execute(null);
            // << radimageeditor-features-commands-example_12_using_fliphorizontalcommand-cs

            // >> radimageeditor-features-commands-example_13_using_executetoolcommand-cs
            ITool tool = new BlurTool();
            this.radImageEditor.Commands.ExecuteTool.Execute(tool);
            // << radimageeditor-features-commands-example_13_using_executetoolcommand-cs

            // >> radimageeditor-features-commands-example_14_using_executetoolcommand-cs
            var context = new FlipCommandContext(Orientation.Vertical);
            RadBitmap newImage = ImageCommands.Flip.Execute(this.radImageEditor.Image, context);
            this.radImageEditor.Image = newImage;
            // << radimageeditor-features-commands-example_14_using_executetoolcommand-cs

            // >> radimageeditor-features-commands-example_15_using_flipcommand_static_methods-cs
            RadBitmap horizontallyFlippedImage = FlipCommand.FlipHorizontal(this.radImageEditor.Image);
            RadBitmap verticallyFlippedImage = FlipCommand.FlipVertical(this.radImageEditor.Image);
            // << radimageeditor-features-commands-example_15_using_flipcommand_static_methods-cs

            // >> radimageeditor-features-commands-example_16_using_rotatecommand-cs
            var context0 = new RotateCommandContext(22, Colors.Green);
            RadBitmap newImage0 = ImageCommands.Rotate.Execute(this.radImageEditor.Image, context);
            this.radImageEditor.Image = newImage;
            // << radimageeditor-features-commands-example_16_using_rotatecommand-cs

            // >> radimageeditor-features-commands-example_17_using_contrastcommand-cs
            var context1 = new ContrastCommandContext(brightness: 0.25, contrast: 0.25);
            RadBitmap newImage1 = ImageCommands.Contrast.Execute(this.radImageEditor.Image, context);
            this.radImageEditor.Image = newImage;
            // << radimageeditor-features-commands-example_17_using_contrastcommand-cs

            // >> radimageeditor-features-commands-example_18_using_blurcommand-cs
            var context2 = new BlurCommandContext(0.5, new Size(500, 500));
            RadBitmap newImage2 = ImageCommands.Blur.Execute(this.radImageEditor.Image, context);
            this.radImageEditor.Image = newImage;
            // << radimageeditor-features-commands-example_18_using_blurcommand-cs

            // >> radimageeditor-features-commands-example_19_using_sharpencommand-cs
            var originalImage = this.radImageEditor.Image;
            var context3 = new SharpenCommandContext(0.5, new Size(originalImage.Width, originalImage.Height));
            RadBitmap newImage3 = ImageCommands.Sharpen.Execute(originalImage, context);
            this.radImageEditor.Image = newImage;
            // << radimageeditor-features-commands-example_19_using_sharpencommand-cs

            // >> radimageeditor-features-commands-example_20_using_hueshiftcommand-cs
            var context4 = new HueShiftCommandContext(40);
            RadBitmap newImage4 = ImageCommands.HueShift.Execute(this.radImageEditor.Image, context);
            this.radImageEditor.Image = newImage;
            // << radimageeditor-features-commands-example_20_using_hueshiftcommand-cs

            // >> radimageeditor-features-commands-example_21_using_invertcolorscommand-cs
            RadBitmap newImage5 = ImageCommands.InvertColors.Execute(this.radImageEditor.Image, null);
            this.radImageEditor.Image = newImage;
            // << radimageeditor-features-commands-example_21_using_invertcolorscommand-cs

            // >> radimageeditor-features-commands-example_22_using_saturationcommand-cs
            var context6 = new SaturationCommandContext(40);
            RadBitmap newImage6 = ImageCommands.Saturation.Execute(this.radImageEditor.Image, context);
            this.radImageEditor.Image = newImage;
            // << radimageeditor-features-commands-example_22_using_saturationcommand-cs

            // >> radimageeditor-features-commands-example_23_using_cropcommand-cs
            var context7 = new CropCommandContext(10, 10, 250, 250);
            RadBitmap newImage7 = ImageCommands.Crop.Execute(this.radImageEditor.Image, context);
            this.radImageEditor.Image = newImage;
            // << radimageeditor-features-commands-example_23_using_cropcommand-cs

            // >> radimageeditor-features-commands-example_24_using_resizecommand-cs
            var context8 = new ResizeCommandContext(250, 250);
            RadBitmap newImage8 = ImageCommands.Resize.Execute(this.radImageEditor.Image, context);
            this.radImageEditor.Image = newImage;
            // << radimageeditor-features-commands-example_24_using_resizecommand-cs

            // >> radimageeditor-features-commands-example_25_using_canvasresizecommand-cs
            var context9 = new CanvasResizeCommandContext(Colors.Green, HorizontalAlignment.Left, VerticalAlignment.Top, 250, 250);
            RadBitmap newImage9 = ImageCommands.CanvasResize.Execute(this.radImageEditor.Image, context);
            this.radImageEditor.Image = newImage;
            // << radimageeditor-features-commands-example_25_using_canvasresizecommand-cs

            // >> radimageeditor-features-commands-example_26_using_roundcornerscommandd-cs
            var context10 = new RoundCornersCommandContext(10, Colors.Green, 2, Colors.Black);
            RadBitmap newImage10 = ImageCommands.RoundCorners.Execute(this.radImageEditor.Image, context);
            this.radImageEditor.Image = newImage;
            // << radimageeditor-features-commands-example_26_using_roundcornerscommandd-cs

            // >> radimageeditor-features-commands-example_27_using_drawtextcommand-cs
            var context11 = new DrawTextCommandContext(16, Colors.Green, "My text", new Point(100, 100), 0);
            RadBitmap newImage11 = ImageCommands.DrawText.Execute(this.radImageEditor.Image, context);
            this.radImageEditor.Image = newImage;
            // << radimageeditor-features-commands-example_27_using_drawtextcommand-cs

            // >> radimageeditor-features-commands-example_28_using_drawcommand-cs
            var path = new Path();
            path.Data = new EllipseGeometry(new Point(100, 100), 10, 10);
            path.Fill = Brushes.Green;
            path.Stroke = Brushes.Red;
            path.StrokeThickness = 3;
            var requiredParent = new Grid();
            requiredParent.Children.Add(path);
            var context12 = new DrawCommandContext(path);
            RadBitmap newImage12 = ImageCommands.Draw.Execute(this.radImageEditor.Image, context);
            this.radImageEditor.Image = newImage;
            // << radimageeditor-features-commands-example_28_using_drawcommand-cs
        }


    }
}