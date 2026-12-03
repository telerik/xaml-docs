Imports System.Windows
Imports System
Imports Telerik.Windows.Controls.Diagrams

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class DiagramItemsShapeRaddiagramsFeaturesShapesConnectors
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddiagram-diagram-items-shape-raddiagrams-features-shapes-connectors-example_1_undo_custom_connectors-vb
        Public Class CustomConnector
            Inherits RadDiagramConnector
            Implements ICloneable
            Private Function Clone() As Object Implements ICloneable.Clone
                Dim diagramConnector As CustomConnector = New CustomConnector()
                diagramConnector.Name = Name
                diagramConnector.Offset = Offset
                Return diagramConnector
            End Function
        End Class
        ' << raddiagram-diagram-items-shape-raddiagrams-features-shapes-connectors-example_1_undo_custom_connectors-vb
    End Class
End Namespace
