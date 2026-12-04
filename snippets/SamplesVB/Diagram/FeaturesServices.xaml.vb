Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.Diagrams
Imports Telerik.Windows.Diagrams.Core
Imports WpfApplication.SamplesCS.DiagramCodeSnippets.HowtoHowtoExcludeShapesFromSerialization

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class FeaturesServices
        Inherits Window
        Private xDiagram As RadDiagram
        Public Sub New()
            Me.InitializeComponent()
            ' >> raddiagram-features-services-block_1-vb
            xDiagram.ServiceLocator.RegisterDefaultServices()
            ' << raddiagram-features-services-block_1-vb

            ' >> raddiagram-features-services-block_2-vb
            xDiagram.ServiceLocator.GetService(Of IResizingService)()
            ' << raddiagram-features-services-block_2-vb

            ' >> raddiagram-features-services-block_4-vb
            xDiagram.ServiceLocator.Register(Of ISerializationService)(New CustomSerializationService(xDiagram))
            xDiagram.ServiceLocator.Register(Of IDataTransferService)(New DataTransferService(xDiagram))
            ' << raddiagram-features-services-block_4-vb
        End Sub



        ' >> raddiagram-features-services-block_3-vb
        Public Class CustomResizingService
            Inherits ResizingService
            Public Sub New(graph As IGraphInternal)
                MyBase.New(graph)
            End Sub
        End Class
        Public Sub RegisterService()
            xDiagram.ServiceLocator.Register(Of IResizingService)(New CustomResizingService(xDiagram))
        End Sub
        ' << raddiagram-features-services-block_3-vb

    End Class
End Namespace
