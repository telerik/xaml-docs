Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Diagrams.Core

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class HowtoCustomizePathPencilTools
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddiagram-howto-customize-path-pencil-tools-block_1-vb
        Public Class MyPathTool_Simple
            Inherits PathTool
        End Class

        Public Class MyPencilTool_Simple
            Inherits PencilTool
        End Class
        ' << raddiagram-howto-customize-path-pencil-tools-block_1-vb

        ' >> raddiagram-howto-customize-path-pencil-tools-block_3-vb
        Public Class MyPathTool
            Inherits PathTool
            Public Sub New(name As String)
                MyBase.New()
                Me.Name = name
            End Sub
        End Class

        Public Partial Class MyPencilTool
            Inherits PencilTool
            Public Sub New(name As String)
                MyBase.New()
                Me.Name = name
            End Sub
        End Class
        ' << raddiagram-howto-customize-path-pencil-tools-block_3-vb

        Private diagram As RadDiagram

        ' >> raddiagram-howto-customize-path-pencil-tools-block_5-vb
        Private Sub diagram_Loaded(sender As Object, e As RoutedEventArgs)
            Dim iservice As IToolService = diagram.ServiceLocator.GetService(Of IToolService)()
            Dim service As ToolService = TryCast(iservice, ToolService)
            If service IsNot Nothing Then
                'create the custom tools
                Dim path = New MyPathTool("PathTool")
                Dim pencil = New MyPencilTool("PencilTool")

                'replace the default tools
                service.ToolList(1) = path
                service.ToolList(2) = pencil

                'activate the custom tools
                service.ActivateTool("PencilTool")
            End If
        End Sub
        ' << raddiagram-howto-customize-path-pencil-tools-block_5-vb

        Public Partial Class MyPencilTool
            ' >> raddiagram-howto-customize-path-pencil-tools-block_7-vb
            Public Overrides Sub CompleteTool()
                MyBase.CompleteTool()

                Dim service = TryCast(Graph, RadDiagram).ServiceLocator.GetService(Of IToolService)()
                service.ActivateTool(PointerTool.ToolName)
            End Sub
            ' << raddiagram-howto-customize-path-pencil-tools-block_7-vb
        End Class
    End Class
End Namespace
