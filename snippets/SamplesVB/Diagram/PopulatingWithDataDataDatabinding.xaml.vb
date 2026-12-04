Imports System.Collections
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.Diagrams.Extensions.ViewModels
Imports Telerik.Windows.Diagrams.Core

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class PopulatingWithDataDataDatabinding
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> raddiagram-populating-with-data-data-databinding-example_12_invoking_the_clearcache_method_of_the_itemcontainergenerator-vb
            TryCast(Me.diagram.ContainerGenerator, GenericContainerGenerator(Of Diagrams.RadDiagramItem)).ClearCache()
            ' << raddiagram-populating-with-data-data-databinding-example_12_invoking_the_clearcache_method_of_the_itemcontainergenerator-vb

            ' >> raddiagram-populating-with-data-data-databinding-example_7_setting_the_graphsource-vb
            Me.diagram.GraphSource = CreatePascalTriangleGraphSource(7)
            ' << raddiagram-populating-with-data-data-databinding-example_7_setting_the_graphsource-vb
        End Sub
        Friend Class WrapperClass12121
            ' >> raddiagram-populating-with-data-data-databinding-example_1_igraphsource_interfaces-vb
            Public Interface IGraphSource
                ReadOnly Property Links As IEnumerable(Of ILink)
                ReadOnly Property Items As IEnumerable
            End Interface

            Public Interface IGraphSourceType(Of T)
                Inherits IGraphSource
                Overloads ReadOnly Property Links As IEnumerable(Of ILink(Of T))
                Overloads ReadOnly Property Items As IEnumerable(Of T)
            End Interface
            ' << raddiagram-populating-with-data-data-databinding-example_1_igraphsource_interfaces-vb
        End Class


        ' >> raddiagram-populating-with-data-data-databinding-example_2_creating_a_viewmodel_for_nodes-vb
        Public Class PascalNode
            Public Property Position As Point
            Public Property PascalNumber As Integer
        End Class
        ' << raddiagram-populating-with-data-data-databinding-example_2_creating_a_viewmodel_for_nodes-vb

        ' >> raddiagram-populating-with-data-data-databinding-example_3_creating_a_viewmodel_for_links-vb
        Public Class PascalEdge
            Implements ILink(Of PascalNode)
            Public Property SourceProp As PascalNode Implements ILink(Of PascalNode).Source

            Public Property TargetProp As PascalNode Implements ILink(Of PascalNode).Target

            Private Property Source As Object Implements ILink.Source
                Get
                    Return SourceProp
                End Get
                Set(value As Object)
                End Set

            End Property

            Private Property Target As Object Implements ILink.Target
                Get
                    Return TargetProp
                End Get
                Set(value As Object)
                End Set
            End Property
        End Class
        ' << raddiagram-populating-with-data-data-databinding-example_3_creating_a_viewmodel_for_links-vb

        ' >> raddiagram-populating-with-data-data-databinding-example_4_implementing_igraphsource-vb
        Public Class PascalTriangleGraphSource
            Implements IGraphSource


            Private _InternalItems As System.Collections.ObjectModel.ObservableCollection(Of WpfApplication.SamplesCS.DiagramCodeSnippets.PopulatingWithDataDataDatabinding.PascalNode), _InternalEdges As System.Collections.ObjectModel.ObservableCollection(Of WpfApplication.SamplesCS.DiagramCodeSnippets.PopulatingWithDataDataDatabinding.PascalEdge)
            Public Sub New()
                InternalItems = New ObservableCollection(Of PascalNode)()
                InternalEdges = New ObservableCollection(Of PascalEdge)()
            End Sub

            Public Property InternalItems As ObservableCollection(Of PascalNode)
                Get
                    Return _InternalItems
                End Get
                Private Set(value As ObservableCollection(Of PascalNode))
                    _InternalItems = value
                End Set
            End Property

            Public Property InternalEdges As ObservableCollection(Of PascalEdge)
                Get
                    Return _InternalEdges
                End Get
                Private Set(value As ObservableCollection(Of PascalEdge))
                    _InternalEdges = value
                End Set
            End Property

            Private ReadOnly Property Links As IEnumerable(Of ILink) Implements IGraphSource.Links
                Get
                    Return InternalEdges
                End Get
            End Property

            Private ReadOnly Property Items As IEnumerable Implements IGraphSource.Items
                Get
                    Return InternalItems
                End Get
            End Property
        End Class
        ' << raddiagram-populating-with-data-data-databinding-example_4_implementing_igraphsource-vb

        ' >> raddiagram-populating-with-data-data-databinding-example_5_populating_the_graph_source-vb
        Const ROOT_X_Position As Integer = 400
        Const ROOT_Y_Position As Integer = 20
        Const X_DELIMITER_WIDTH As Integer = 80
        Const Y_DELIMITER_HEIGHT As Integer = 60
        Const X_START_NEGATIVE_OFFSET As Integer = 40

        Private Function CreatePascalTriangleGraphSource(levels As Integer) As IGraphSource
            Dim graph As PascalTriangleGraphSource = New PascalTriangleGraphSource()
            For i = 0 To levels - 1
                For j = 0 To i + 1 - 1
                    Dim node As PascalNode = New PascalNode() With {
                            .Position = New Point() With {
        .Y = ROOT_Y_Position + i * Y_DELIMITER_HEIGHT,
        .X = ROOT_X_Position - i * X_START_NEGATIVE_OFFSET + j * X_DELIMITER_WIDTH
    },
    .PascalNumber = Binom(i, j)
}
                    graph.InternalItems.Add(node)
                    Dim currIndex As Integer = i * (i + 1) / 2 + j
                    If j = 0 Then graph.InternalEdges.Add(New PascalEdge() With {
                        .SourceProp = graph.InternalItems(currIndex - i),
                        .TargetProp = node
                    })
                    If j = i AndAlso i <> 0 Then graph.InternalEdges.Add(New PascalEdge() With {
                        .SourceProp = graph.InternalItems(currIndex - i - 1),
                        .TargetProp = node
                    })
                    If 0 < j AndAlso j < i Then
                        graph.InternalEdges.Add(New PascalEdge() With {
                            .SourceProp = graph.InternalItems(currIndex - i - 1),
                            .TargetProp = node
                        })
                        graph.InternalEdges.Add(New PascalEdge() With {
                            .SourceProp = graph.InternalItems(currIndex - i),
                            .TargetProp = node
                        })
                    End If
                Next
            Next
            Return graph
        End Function

        Private Function Binom(n As Integer, k As Integer) As Integer
            Return FactN(n) / (FactN(k) * FactN(n - k))
        End Function

        Private Function FactN(n As Integer) As Integer
            If n = 0 OrElse n = 1 Then Return 1
            Dim res = 1
            For i = 1 To n
                res = res * i
            Next
            Return res
        End Function
        ' << raddiagram-populating-with-data-data-databinding-example_5_populating_the_graph_source-vb



        ' >> raddiagram-populating-with-data-data-databinding-example_8_defining_a_model-vb
        Public Class Person
            Inherits NodeViewModelBase
            Public Sub New(name As String)
                Me.Name = name
            End Sub

            Public Property Name As String
                Get
                    Return Content.ToString()
                End Get
                Set(value As String)
                    Content = value
                    OnPropertyChanged("Name")
                End Set
            End Property

            Public Overrides Function ToString() As String
                Return Name
            End Function
        End Class
        ' << raddiagram-populating-with-data-data-databinding-example_8_defining_a_model-vb

        ' >> raddiagram-populating-with-data-data-databinding-example_9_implement_observablegraphsourcebase-vb
        Public Class DataStore
            Inherits ObservableGraphSourceBase(Of NodeViewModelBase, LinkViewModelBase(Of NodeViewModelBase))
            Public Sub New()
                AddNode(New Person("Johnny Carter"))
                AddNode(New Person("Alexandra Morgan"))
                AddNode(New Person("Jeff Kadensky"))
            End Sub

            Public Overrides Sub AddNode(node As NodeViewModelBase)
                If Not (TypeOf node Is Person) Then node = New Person("New Person!")
                MyBase.AddNode(node)
            End Sub
        End Class
        ' << raddiagram-populating-with-data-data-databinding-example_9_implement_observablegraphsourcebase-vb

        Public Class DataStore2
            Inherits ObservableGraphSourceBase(Of NodeViewModelBase, LinkViewModelBase(Of NodeViewModelBase))
            ' >> raddiagram-populating-with-data-data-databinding-example_11_overriding_the_addnode_method-vb
            Public Overrides Sub AddNode(node As NodeViewModelBase)
                If Not (TypeOf node Is Person) Then node = New Person("New Person!")
                MyBase.AddNode(node)
            End Sub
            ' << raddiagram-populating-with-data-data-databinding-example_11_overriding_the_addnode_method-vb
        End Class

    End Class
End Namespace
