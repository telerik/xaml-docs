Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.Diagrams
Imports Telerik.Windows.Controls.Diagrams.Extensions

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class FeaturesPrinting
        Inherits Window
        Private xDiagram As RadDiagram

        Public Sub New()
            Me.InitializeComponent()

            ' >> raddiagram-features-printing-block_1-vb
            xDiagram.Print(New RadDiagramPrintSettings("My Diagramming Solution", New Thickness(22, 15, 22, 15)))
            ' << raddiagram-features-printing-block_1-vb

            ' >> raddiagram-features-printing-block_2-vb
            xDiagram.Print(New RadDiagramPrintSettings("My Diagramming Solution", New Thickness(22, 15, 22, 15), 300))
            ' << raddiagram-features-printing-block_2-vb
        End Sub


        ' >> raddiagram-features-printing-block_4-vb
        Private Sub Print(sender As Object, e As RoutedEventArgs)
            Me.diagram.Print()
        End Sub
        ' << raddiagram-features-printing-block_4-vb

        ' >> raddiagram-features-printing-block_8-vb
        Private Sub OpenPrintPreview(sender As Object, e As RoutedEventArgs)
            Dim printPreviewWindow = New RadWindow()
            Dim printPreview = New RadDiagramPrintPreview With {
                .Diagram = Me.diagram2
            }
            printPreviewWindow.Content = printPreview
            printPreviewWindow.ResizeMode = ResizeMode.NoResize
            printPreviewWindow.Width = 800
            printPreviewWindow.Height = 600
            printPreviewWindow.ShowDialog()
        End Sub
        ' << raddiagram-features-printing-block_8-vb
    End Class
End Namespace
