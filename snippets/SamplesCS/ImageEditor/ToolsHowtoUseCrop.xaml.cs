using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Media.Imaging.Tools;

namespace WpfApplication.SamplesCS.ImageEditor
{
    public partial class ToolsHowtoUseCrop : Window
    {
        public ToolsHowtoUseCrop()
        {
            this.InitializeComponent();
            // >> radimageeditor-tools-howto-use-crop-example_2_executing_a_croptool-cs
            this.ImageEditorUI.ImageEditor.ExecuteTool(new CropTool());
            // << radimageeditor-tools-howto-use-crop-example_2_executing_a_croptool-cs

            // >> radimageeditor-tools-howto-use-crop-example_4_set_initial_size_in_code_behind-cs
            CropTool cropTool = new CropTool();
            cropTool.InitialSize = new Size(150, 150);
            this.ImageEditorUI.ImageEditor.ExecuteTool(cropTool);
            // << radimageeditor-tools-howto-use-crop-example_4_set_initial_size_in_code_behind-cs

            // >> radimageeditor-tools-howto-use-crop-example_6_set_fixed_size_in_code_behind-cs
            CropTool cropTool1 = new CropTool();
            cropTool.FixedSize = new Size(200, 100);
            this.ImageEditorUI.ImageEditor.ExecuteTool(cropTool);
            // << radimageeditor-tools-howto-use-crop-example_6_set_fixed_size_in_code_behind-cs

            // >> radimageeditor-tools-howto-use-crop-example_8_set_fixed_aspect_ratio_in_code_behind-cs
            CropTool cropTool2 = new CropTool();
            cropTool.AspectRatio = 0.5;
            this.ImageEditorUI.ImageEditor.ExecuteTool(cropTool);
            // << radimageeditor-tools-howto-use-crop-example_8_set_fixed_aspect_ratio_in_code_behind-cs
        }


    }
}