Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Diagrams.Core
Imports System.Linq

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class HowtoRaddiagramsIterateOverTheDiagramItems
        Inherits Window
        Private xDiagram As RadDiagram
        Private diagram As RadDiagram
        Private shape As RadDiagramShape
        Public Sub New()
            Me.InitializeComponent()
            ' >> raddiagram-howto-raddiagrams-iterate-over-the-diagram-items-block_2-vb       
            xDiagram.GetOutgoingConnectionsForShape(shape)
            xDiagram.GetIncomingConnectionsForShape(shape)
            ' << raddiagram-howto-raddiagrams-iterate-over-the-diagram-items-block_2-vb

            ' >> raddiagram-howto-raddiagrams-iterate-over-the-diagram-items-block_1-vb
            'your custom logic goes here
            Enumerable.ToList(diagram.Shapes).ForEach(Sub(x) TryCast(x, RadDiagramShape).Content = "Shape")
            ' << raddiagram-howto-raddiagrams-iterate-over-the-diagram-items-block_1-vb
        End Sub

    End Class
End Namespace
