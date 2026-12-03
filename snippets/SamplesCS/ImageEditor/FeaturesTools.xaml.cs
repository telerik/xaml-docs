using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Media.Imaging.Tools;

namespace WpfApplication.SamplesCS.ImageEditor
{
    public partial class FeaturesTools : Window
    {
        public FeaturesTools()
        {
            this.InitializeComponent();
            // >> radimageeditor-features-tools-example_1_executing_a_tool_in_code-cs
            this.radImageEditor.ExecuteTool(new BlurTool());
            // << radimageeditor-features-tools-example_1_executing_a_tool_in_code-cs
        }


    }
}