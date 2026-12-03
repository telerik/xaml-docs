Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Diagrams.Core

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class PerformanceTipsTricks
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> raddiagram-performance-tips-tricks-clear_the_raddiagram_cache-vb
            TryCast(xDiagram.ContainerGenerator, GenericContainerGenerator(Of Diagrams.RadDiagramItem)).ClearCache()
            ' << raddiagram-performance-tips-tricks-clear_the_raddiagram_cache-vb
        End Sub


        Private xDiagram As RadDiagram
        ' >> raddiagram-performance-tips-tricks-disabling_the_segmentationservice-vb
        Public Sub MainWindow()
            Me.InitializeComponent()
            xDiagram.ServiceLocator.Register(Of ISegmentationService)(New CustomSegmentationService(xDiagram))
        End Sub

        Public Class CustomSegmentationService
            Inherits SegmentationService
            Public Sub New(graph As IGraphInternal)
                MyBase.New(graph)
            End Sub

            Public Overrides ReadOnly Property IsSegmentationEnabled As Boolean
                Get
                    Return False
                End Get
            End Property
        End Class
        ' << raddiagram-performance-tips-tricks-disabling_the_segmentationservice-vb

        Private diagram As RadDiagram
        Private settings As Object
        ' >> raddiagram-performance-tips-tricks-suppress_selection_while_pasting-vb
        Private viewModel As MainViewModel

        Public Sub MainWindow2()
            Me.InitializeComponent()
            viewModel = New MainViewModel()
            diagram.GraphSource = viewModel.GraphSource
        End Sub
        Private Sub LayoutButtonClicked(sender As Object, e As RoutedEventArgs)
            diagram.GraphSource = Nothing
            diagram.GraphSource = viewModel.GraphSource

            ' In a case you are using Diagram Layout
            SetLayoutRoots() ' custom method to set again the roots
            diagram.LayoutAsync(LayoutType.Tree, settings)
        End Sub
        ' << raddiagram-performance-tips-tricks-suppress_selection_while_pasting-vb

        Private Sub SetLayoutRoots()

        End Sub
        Friend Class MainViewModel
            Public Property GraphSource As IGraphSource
        End Class
    End Class
End Namespace
