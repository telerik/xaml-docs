using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Diagrams.Core;
using static WpfApplication.SamplesCS.DiagramCodeSnippets.HowtoCustomizePathPencilTools;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class DiagramToolsRadcustomization : Window
    {
        RadDiagram xDiagram;
        public DiagramToolsRadcustomization()
        {
            this.InitializeComponent();
            // >> raddiagram-diagram-tools-radcustomization-example_1_getting_a_tool_by_name-cs
            ToolService toolService = xDiagram.ServiceLocator.GetService<IToolService>() as ToolService;
            PencilTool pencilTool = (PencilTool)toolService.FindTool(PencilTool.ToolName);
            // << raddiagram-diagram-tools-radcustomization-example_1_getting_a_tool_by_name-cs
        }
        void Method3()
        {
            // >> raddiagram-diagram-tools-radcustomization-example_4_register_a_new_tool-cs
            ToolService toolService = xDiagram.ServiceLocator.GetService<IToolService>() as ToolService;
            MyCustomTool myCustomTool = new MyCustomTool("MyCustomTool");
            toolService.ToolList.Add(myCustomTool);
            // << raddiagram-diagram-tools-radcustomization-example_4_register_a_new_tool-cs
        }
        void Method1()
        {
            // >> raddiagram-diagram-tools-radcustomization-example_2_getting_a_tool_by_index-cs
            ToolService toolService = xDiagram.ServiceLocator.GetService<IToolService>() as ToolService;
            PencilTool pencilTool = (PencilTool)toolService.ToolList[2];
            // << raddiagram-diagram-tools-radcustomization-example_2_getting_a_tool_by_index-cs
        }
        void Method2()
        {
            // >> raddiagram-diagram-tools-radcustomization-example_3_replace_an_existing_tool-cs
            ToolService toolService = xDiagram.ServiceLocator.GetService<IToolService>() as ToolService;
            toolService.ToolList[2] = new MyPencilTool("MyPencilTool");
            // << raddiagram-diagram-tools-radcustomization-example_3_replace_an_existing_tool-cs
        }
        class MyPencilTool : ITool
        {
            private string v;

            public MyPencilTool(string v)
            {
                this.v = v;
            }

            public bool ActivateTool() => true;
            public bool DeactivateTool() => true;
            public void Initialize(IGraphServiceLocator serviceLocator) { }
            public bool IsEnabled { get; set; } = true;
            public bool IsActive => false;
            public string Name => v;
            public IGraphInternal Graph => null;
            public IToolService ToolService { get; set; }
        }

        class MyCustomTool : ITool
        {
            private string v;

            public MyCustomTool(string v)
            {
                this.v = v;
            }

            public bool ActivateTool() => true;
            public bool DeactivateTool() => true;
            public void Initialize(IGraphServiceLocator serviceLocator) { }
            public bool IsEnabled { get; set; } = true;
            public bool IsActive => false;
            public string Name => v;
            public IGraphInternal Graph => null;
            public IToolService ToolService { get; set; }
        }
    }
}