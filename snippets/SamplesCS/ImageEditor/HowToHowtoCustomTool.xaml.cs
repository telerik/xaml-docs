using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Media.Imaging.Commands;
using Telerik.Windows.Media.Imaging;
using System.Windows.Controls;
using System.Windows.Media;
using Telerik.Windows.Media.Imaging.Tools.UI;
using Telerik.Windows.Diagrams.Core;
using Telerik.Windows.Media.Imaging.Tools;
using System;

namespace WpfApplication.SamplesCS.ImageEditor
{
    public partial class HowToHowtoCustomTool : Window
    {
        public HowToHowtoCustomTool()
        {
            this.InitializeComponent();
        }

        // >> radimageeditor-how-to-howto-custom-tool-example_1_create_a_tool-cs
        public class WatermarkTool : Telerik.Windows.Media.Imaging.Tools.ITool
        // << radimageeditor-how-to-howto-custom-tool-example_1_create_a_tool-cs
        {
            public static object DefaultOpacity { get; internal set; }
            public static object DefaultScale { get; internal set; }
            public static object DefaultRotation { get; internal set; }

            public bool IsPreviewOverlay => throw new System.NotImplementedException();

            public bool IsDirty => throw new System.NotImplementedException();

            public bool AffectsLayout => throw new System.NotImplementedException();

            public bool IsResetSettingsSupported => throw new System.NotImplementedException();

            public void AttachUI(ToolInitInfo previewInitInfo)
            {
                throw new System.NotImplementedException();
            }

            public void DetachUI()
            {
                throw new System.NotImplementedException();
            }

            public IImageCommand GetCommand()
            {
                throw new System.NotImplementedException();
            }

            public object GetContext()
            {
                throw new System.NotImplementedException();
            }

            public UIElement GetSettingsUI()
            {
                throw new System.NotImplementedException();
            }

            public void ResetSettings()
            {
                throw new System.NotImplementedException();
            }
        }


        // >> radimageeditor-how-to-howto-custom-tool-example_2_create_command-cs
        private WatermarkCommand watermarkCommand;
        public class WatermarkCommand : IImageCommand
        {
            public RadBitmap Execute(RadBitmap source, object context)
            {
                WatermarkCommandContext myContext = (WatermarkCommandContext)context;
                Grid grid = new Grid();
                grid.Children.Add(new Image()
                {
                    Source = source.Bitmap,
                    Stretch = Stretch.None
                });

                Image image = new Image()
                {
                    Source = myContext.Image.Bitmap,
                    Stretch = Stretch.None,
                    Opacity = myContext.Opacity,
                };

                ScaleTransform scaleTransform = new ScaleTransform();
                scaleTransform.ScaleX = myContext.Scale;
                scaleTransform.ScaleY = myContext.Scale;

                RotateTransform rotateTransform = new RotateTransform();
                rotateTransform.Angle = myContext.Rotation;

                TransformGroup transform = new TransformGroup();
                transform.Children.Add(rotateTransform);
                transform.Children.Add(scaleTransform);

                image.RenderTransform = transform;
                image.RenderTransformOrigin = new Point(0.5, 0.5);

                grid.Children.Add(image);
                return new RadBitmap(source.Width, source.Height, grid);
            }
        }
        // << radimageeditor-how-to-howto-custom-tool-example_2_create_command-cs

        // >> radimageeditor-how-to-howto-custom-tool-example_3_create_command_context-cs
        public class WatermarkCommandContext
        {
            public double Opacity { get; private set; }
            public double Rotation { get; private set; }
            public double Scale { get; private set; }
            public RadBitmap Image { get; private set; }
            public WatermarkCommandContext(double opacity, double rotation, double scale, RadBitmap image)
            {
                this.Opacity = opacity;
                this.Rotation = rotation;
                this.Scale = scale;
                this.Image = image;
            }
        }
        // << radimageeditor-how-to-howto-custom-tool-example_3_create_command_context-cs

        // >> radimageeditor-how-to-howto-custom-tool-example_5_interaction_logic_for_tool_settings-cs
        public partial class WatermarkToolSettings : ToolSettingsHeader
        {

            public WatermarkToolSettings()
            {
                InitializeComponent();
                this.opacity.Value = WatermarkTool.DefaultOpacity;
                this.scale.Value = WatermarkTool.DefaultScale;
                this.rotation.Value = WatermarkTool.DefaultRotation;
            }
            // << radimageeditor-how-to-howto-custom-tool-example_5_interaction_logic_for_tool_settings-cs
            private Rotation rotation;
            private Scale scale;
            private Opacity opacity;
            void InitializeComponent()
            {
            }
        }

        public partial class WatermarkToolSettings2 : ToolSettingsHeader
        {
            private RadImageEditor currnetEditor;
            private Panel previewPanel;
            private UIElement watermarkImage;
            private bool isDirty;
            private Settings settings;

            public object DefaultScale { get; private set; }
            public object DefaultRotation { get; private set; }
            public object DefaultOpacity { get; private set; }

            private void UpdateScaleFactor()
            {
                throw new NotImplementedException();
            }
            private void currnetEditor_ScaleFactorChanged(object sender, SizeChangedEventArgs e)
            {
                throw new NotImplementedException();
            }
            private void currnetEditor_ScaleFactorChanged(object sender, EventArgs e)
            {
                throw new NotImplementedException();
            }

            // >> radimageeditor-how-to-howto-custom-tool-example_6_implement_ui_settings_related_methods-cs
            public void AttachUI(ToolInitInfo previewInitInfo)
            {
                this.currnetEditor = previewInitInfo.ImageEditor;
                this.previewPanel = previewInitInfo.PreviewPanel;
                this.currnetEditor.ScaleFactorChanged += currnetEditor_ScaleFactorChanged;
                this.previewPanel.SizeChanged += currnetEditor_ScaleFactorChanged;
                this.previewPanel.Children.Add(this.watermarkImage);
                this.UpdateScaleFactor();
            }



            public void DetachUI()
            {
                this.currnetEditor.ScaleFactorChanged -= currnetEditor_ScaleFactorChanged;
                this.previewPanel.SizeChanged -= currnetEditor_ScaleFactorChanged;
                this.previewPanel.Children.Clear();
                this.currnetEditor = null;
                this.previewPanel = null;
            }
            public void ResetSettings()
            {
                this.isDirty = false;
                this.settings.opacity.Value = DefaultOpacity;
                this.settings.rotation.Value = DefaultRotation;
                this.settings.scale.Value = DefaultScale;
            }
            // << radimageeditor-how-to-howto-custom-tool-example_6_implement_ui_settings_related_methods-cs


        }
        private class Settings
        {
            internal Opacity opacity;
            internal Rotation rotation;
            internal Scale scale;


        }
        internal class Scale
        {
            public object Value { get; internal set; }
        }

        internal class Rotation
        {
            public object Value { get; internal set; }
        }
        internal class Opacity
        {
            public object Value { get; internal set; }
        }
    }

}