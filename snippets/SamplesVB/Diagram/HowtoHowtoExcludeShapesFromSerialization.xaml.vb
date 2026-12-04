Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.Diagrams.Extensions.ViewModels
Imports System
Imports Telerik.Windows.Diagrams.Core
Imports System.Collections.Generic
Imports System.Xml.Linq
Imports System.Linq
Imports Telerik.Windows.Controls.Diagrams.Extensions
Imports System.Windows.Input
Imports Telerik.Windows.Controls.Diagrams

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class HowtoHowtoExcludeShapesFromSerialization
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddiagram-howto-howto-exclude-shapes-from-serialization-example_1_creating_view_models-vb
        Public Class Node
            Inherits NodeViewModelBase
            Public Property IsStatic As Boolean
            Public Property Id As Guid
        End Class
        Public Class Link
            Inherits LinkViewModelBase(Of NodeViewModelBase)
        End Class
        Public Class MyGraphSource
            Inherits SerializableGraphSourceBase(Of Node, Link)
            Public Sub New()
                Dim saveShape As Node = New Node() With {
                    .Content = "Shape 1",
                    .Position = New Point(122, 122)
                }
                Dim notSaveShape As Node = New Node() With {
                    .Content = "Shape 2",
                    .Position = New Point(500, 100),
                    .IsStatic = True
                }
                AddNode(saveShape)
                AddNode(notSaveShape)
            End Sub

            Public Overrides Function GetNodeUniqueId(node As Node) As String
                Return node.Id.ToString()
            End Function

            Public Overrides Sub SerializeNode(node As Node, info As SerializationInfo)
                MyBase.SerializeNode(node, info)
                info("Content") = node.Content
                info("IsStatic") = node.IsStatic
            End Sub

            Public Overrides Function DeserializeNode(shape As IShape, info As SerializationInfo) As Node
                MyBase.DeserializeNode(shape, info)
                If info("Content") IsNot Nothing Then
                    Return New Node() With {
    .Content = info("Content").ToString(),
    .IsStatic = If(Equals(info("IsStatic").ToString(), "true"), True, False)
}
                End If
                Return Nothing
            End Function
        End Class
        ' << raddiagram-howto-howto-exclude-shapes-from-serialization-example_1_creating_view_models-vb

        ' >> raddiagram-howto-howto-exclude-shapes-from-serialization-example_2_creating_custom_serializationservice-vb
        Public Class CustomSerializationService
            Inherits SerializationService
            Public Sub New(graph As IGraphInternal)
                MyBase.New(graph)
            End Sub

            Public Overrides Function SerializeShapes(shapes As IEnumerable(Of IShape)) As XElement
                Dim filteredShapes = shapes.Where(Function(x) TypeOf x Is RadDiagramShape AndAlso TypeOf TryCast(x, RadDiagramShape).DataContext Is Node AndAlso TryCast(TryCast(x, RadDiagramShape).DataContext, Node).IsStatic = False)

                Return MyBase.SerializeShapes(filteredShapes)
            End Function
        End Class
        ' << raddiagram-howto-howto-exclude-shapes-from-serialization-example_2_creating_custom_serializationservice-vb


        Public Partial Class MainWindow
            Inherits Window
            Private diagram As RadDiagram
            ' >> raddiagram-howto-howto-exclude-shapes-from-serialization-example_2_register_the_custom_serializationservice-vb
            Private fileManager As FileManager
            Public Sub New()
                diagram.GraphSource = New MyGraphSource()
                fileManager = New FileManager(diagram)
                diagram.ServiceLocator.Register(Of ISerializationService)(New CustomSerializationService(diagram))
            End Sub

            Shared Sub New()
                Dim saveBinding = New CommandBinding(DiagramCommands.Save, AddressOf ExecuteSave)
                Dim openBinding = New CommandBinding(DiagramCommands.Open, AddressOf ExecuteOpen)

                CommandManager.RegisterClassCommandBinding(GetType(MainWindow), saveBinding)
                CommandManager.RegisterClassCommandBinding(GetType(MainWindow), openBinding)
            End Sub

            Private Shared Sub ExecuteOpen(sender As Object, e As ExecutedRoutedEventArgs)
                Dim owner = TryCast(sender, MainWindow)
                If owner IsNot Nothing Then
                    owner.diagram.Clear()
                    owner.fileManager.LoadFromFile()
                End If
            End Sub

            Private Shared Sub ExecuteSave(sender As Object, e As ExecutedRoutedEventArgs)
                Dim owner = TryCast(sender, MainWindow)
                If owner IsNot Nothing Then
                    owner.fileManager.SaveToFile()
                End If
            End Sub
            ' << raddiagram-howto-howto-exclude-shapes-from-serialization-example_2_register_the_custom_serializationservice-vb
        End Class
    End Class
End Namespace
