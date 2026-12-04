Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Linq

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class HowtoMaintainShapesPositionsWhenResizingTheDiagram
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        Private radDiagram As RadDiagram

        ' >> raddiagram-howto-maintain-shapes-positions-when-resizing-the-diagram-block_1-vb
        Private Sub RadDiagram_SizeChanged(sender As Object, e As SizeChangedEventArgs)
            If e.PreviousSize.Width <> 0 AndAlso e.PreviousSize.Height <> 0 Then
                Dim deltaX = e.NewSize.Width / e.PreviousSize.Width
                Dim deltaY = e.NewSize.Height / e.PreviousSize.Height

                Enumerable.ToList(radDiagram.Shapes).ForEach(Sub(x)
                                                                 x.Position = New Point(x.Position.X * deltaX, x.Position.Y * deltaY)
                                                                 x.Width = x.Width * deltaX
                                                                 x.Height = x.Height * deltaY
                                                             End Sub)
            End If
        End Sub
        ' << raddiagram-howto-maintain-shapes-positions-when-resizing-the-diagram-block_1-vb
    End Class
End Namespace
