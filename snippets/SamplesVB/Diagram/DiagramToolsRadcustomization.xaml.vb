Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Diagrams.Core

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class DiagramToolsRadcustomization
        Inherits Window
        Private xDiagram As RadDiagram
        Public Sub New()
            Me.InitializeComponent()
            ' >> raddiagram-diagram-tools-radcustomization-example_1_getting_a_tool_by_name-vb
            Dim toolService As ToolService = TryCast(xDiagram.ServiceLocator.GetService(Of IToolService)(), ToolService)
            Dim customPencilTool = CType(toolService.FindTool(PencilTool.ToolName), PencilTool)
            ' << raddiagram-diagram-tools-radcustomization-example_1_getting_a_tool_by_name-vb
        End Sub
        Private Sub Method3()
            ' >> raddiagram-diagram-tools-radcustomization-example_4_register_a_new_tool-vb
            Dim toolService As ToolService = TryCast(xDiagram.ServiceLocator.GetService(Of IToolService)(), ToolService)
            Dim myCustomTool As MyCustomTool = New MyCustomTool("MyCustomTool")
            toolService.ToolList.Add(myCustomTool)
            ' << raddiagram-diagram-tools-radcustomization-example_4_register_a_new_tool-vb
        End Sub
        Private Sub Method1()
            ' >> raddiagram-diagram-tools-radcustomization-example_2_getting_a_tool_by_index-vb
            Dim toolService As ToolService = TryCast(xDiagram.ServiceLocator.GetService(Of IToolService)(), ToolService)
            Dim customPencilTool = CType(toolService.ToolList(2), PencilTool)
            ' << raddiagram-diagram-tools-radcustomization-example_2_getting_a_tool_by_index-vb
        End Sub
        Private Sub Method2()
            ' >> raddiagram-diagram-tools-radcustomization-example_3_replace_an_existing_tool-vb
            Dim toolService As ToolService = TryCast(xDiagram.ServiceLocator.GetService(Of IToolService)(), ToolService)
            toolService.ToolList(2) = New MyPencilTool("MyPencilTool")
            ' << raddiagram-diagram-tools-radcustomization-example_3_replace_an_existing_tool-vb
        End Sub
        Friend Class MyPencilTool
            Implements ITool
            Private v As String

            Public Sub New(v As String)
                Me.v = v
            End Sub

            Public Function ActivateTool() As Boolean Implements ITool.ActivateTool
                Return True
            End Function
            Public Function DeactivateTool() As Boolean Implements ITool.DeactivateTool
                Return True
            End Function
            Public Sub Initialize(serviceLocator As IGraphServiceLocator) Implements ITool.Initialize
            End Sub
            Public Property IsEnabled As Boolean = True Implements ITool.IsEnabled
            Public ReadOnly Property IsActive As Boolean Implements ITool.IsActive
                Get
                    Return False
                End Get
            End Property
            Public ReadOnly Property Name As String Implements ITool.Name
                Get
                    Return v
                End Get
            End Property
            Public ReadOnly Property Graph As IGraphInternal Implements ITool.Graph
                Get
                    Return Nothing
                End Get
            End Property
            Public Property ToolService As IToolService Implements ITool.ToolService
        End Class

        Friend Class MyCustomTool
            Implements ITool
            Private v As String

            Public Sub New(v As String)
                Me.v = v
            End Sub

            Public Function ActivateTool() As Boolean Implements ITool.ActivateTool
                Return True
            End Function
            Public Function DeactivateTool() As Boolean Implements ITool.DeactivateTool
                Return True
            End Function
            Public Sub Initialize(serviceLocator As IGraphServiceLocator) Implements ITool.Initialize
            End Sub
            Public Property IsEnabled As Boolean = True Implements ITool.IsEnabled
            Public ReadOnly Property IsActive As Boolean Implements ITool.IsActive
                Get
                    Return False
                End Get
            End Property
            Public ReadOnly Property Name As String Implements ITool.Name
                Get
                    Return v
                End Get
            End Property
            Public ReadOnly Property Graph As IGraphInternal Implements ITool.Graph
                Get
                    Return Nothing
                End Get
            End Property
            Public Property ToolService As IToolService Implements ITool.ToolService
        End Class
    End Class
End Namespace
