Imports System.Windows
Imports Telerik.Windows.Controls.Diagrams.Extensions

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class ExtensionsThumbnail
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> raddiagram-extensions-thumbnail-block_2-vb
            Dim xDiagramThumbnail As RadDiagramThumbnail = New RadDiagramThumbnail() With {
                .Diagram = Me.xDiagram
            }

            Me.LayoutRoot.Children.Add(xDiagramThumbnail)
            ' << raddiagram-extensions-thumbnail-block_2-vb
        End Sub


    End Class
End Namespace
