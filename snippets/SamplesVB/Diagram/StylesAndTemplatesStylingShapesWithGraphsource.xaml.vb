Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.Diagrams.Extensions.ViewModels
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class StylesAndTemplatesStylingShapesWithGraphsource
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddiagram-styles-and-templates-styling-shapes-with-graphsource-example_1_creating_the_viewmodels-vb
        Public Class ContainerModel
            Inherits ContainerNodeViewModelBase(Of Object)
        End Class
        Public Class Model
            Inherits NodeViewModelBase
        End Class
        Public Class Link
            Inherits LinkViewModelBase(Of NodeViewModelBase)
        End Class
        Public Class MyGraphSource
            Inherits ObservableGraphSourceBase(Of NodeViewModelBase, Link)
            Public Sub New()
                Dim containerModel As ContainerModel = New ContainerModel() With {
                    .Content = "Container Model",
                    .Position = New Point(250, 100)
                }
                Dim model As Model = New Model() With {
    .Content = "Custom Model",
    .Position = New Point(250, 100)
}
                containerModel.AddItem(model)
                AddNode(containerModel)
            End Sub
        End Class
        ' << raddiagram-styles-and-templates-styling-shapes-with-graphsource-example_1_creating_the_viewmodels-vb

        ' >> raddiagram-styles-and-templates-styling-shapes-with-graphsource-example_3_setting_graphsource_property-vb
        Public Sub MainWindow()
            Me.InitializeComponent()
            Me.diagram.GraphSource = New MyGraphSource()
        End Sub
        Private Sub RadButton_Click(sender As Object, e As RoutedEventArgs)
            Dim button = TryCast(sender, RadButton)
            Select Case button.Content
                Case "Pointer Tool"
                    Me.diagram.ActiveTool = Telerik.Windows.Diagrams.Core.MouseTool.PointerTool
                Case "Path Tool"
                    Me.diagram.ActiveTool = Telerik.Windows.Diagrams.Core.MouseTool.PathTool
                Case "Pencil Tool"
                    Me.diagram.ActiveTool = Telerik.Windows.Diagrams.Core.MouseTool.PencilTool
                Case "Text Tool"
                    Me.diagram.ActiveTool = Telerik.Windows.Diagrams.Core.MouseTool.TextTool
                Case "Connector Tool"
                    Me.diagram.ActiveTool = Telerik.Windows.Diagrams.Core.MouseTool.ConnectorTool
                Case Else
            End Select
        End Sub
        ' << raddiagram-styles-and-templates-styling-shapes-with-graphsource-example_3_setting_graphsource_property-vb


    End Class
    ' >> raddiagram-styles-and-templates-styling-shapes-with-graphsource-example_4_creating_a_custom_styleselector-vb
    Public Class ShapeStyleSelector
        Inherits StyleSelector
        Public Property ContainerStyle As Style
        Public Property ShapeStyle As Style
        Public Property TextToolShape As Style
        Public Overrides Function SelectStyle(item As Object, container As DependencyObject) As Style
            If TypeOf container Is RadDiagramContainerShape Then
                Return ContainerStyle
            End If

            If TypeOf container Is RadDiagramShape Then
                Return ShapeStyle
            End If

            If TypeOf container Is RadDiagramTextShape Then
                Return TextToolShape
            End If
            Return MyBase.SelectStyle(item, container)
        End Function
    End Class
    ' << raddiagram-styles-and-templates-styling-shapes-with-graphsource-example_4_creating_a_custom_styleselector-vb
End Namespace
