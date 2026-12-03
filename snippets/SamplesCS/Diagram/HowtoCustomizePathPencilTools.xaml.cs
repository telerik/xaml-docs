using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Diagrams.Core;
using Telerik.Windows.Controls.Diagrams;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class HowtoCustomizePathPencilTools : Window
    {
        public HowtoCustomizePathPencilTools()
        {
            this.InitializeComponent();
        }

        // >> raddiagram-howto-customize-path-pencil-tools-block_1-cs
        public class MyPathTool_Simple : PathTool
        {
        }

        public class MyPencilTool_Simple : PencilTool
        {
        }
        // << raddiagram-howto-customize-path-pencil-tools-block_1-cs

        // >> raddiagram-howto-customize-path-pencil-tools-block_3-cs
        public class MyPathTool : PathTool
        {
            public MyPathTool(string name) : base()
            {
                this.Name = name;
            }
        }

        public partial class MyPencilTool : PencilTool
        {
            public MyPencilTool(string name) : base()
            {
                this.Name = name;
            }
        }
        // << raddiagram-howto-customize-path-pencil-tools-block_3-cs

        private RadDiagram diagram;

        // >> raddiagram-howto-customize-path-pencil-tools-block_5-cs
        void diagram_Loaded(object sender, RoutedEventArgs e)
        {
            IToolService iservice = this.diagram.ServiceLocator.GetService<IToolService>();
            ToolService service = iservice as ToolService;
            if (service != null)
            {
                //create the custom tools
                var path = new MyPathTool("PathTool");
                var pencil = new MyPencilTool("PencilTool");

                //replace the default tools
                service.ToolList[1] = path;
                service.ToolList[2] = pencil;

                //activate the custom tools
                service.ActivateTool("PencilTool");
            }
        }
        // << raddiagram-howto-customize-path-pencil-tools-block_5-cs

        public partial class MyPencilTool
        {
            // >> raddiagram-howto-customize-path-pencil-tools-block_7-cs
            public override void CompleteTool()
            {
                base.CompleteTool();

                var service = (this.Graph as RadDiagram).ServiceLocator.GetService<IToolService>();
                service.ActivateTool(PointerTool.ToolName);
            }
            // << raddiagram-howto-customize-path-pencil-tools-block_7-cs
        }
    }
}