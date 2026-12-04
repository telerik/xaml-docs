Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class HowtoDisplayScroll
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddiagram-howto-display-scroll-block_3-vb
        Private Sub EnableScrollBars()
            ScrollViewer.SetHorizontalScrollBarVisibility(Me.xDiagram, ScrollBarVisibility.Visible)
            ScrollViewer.SetVerticalScrollBarVisibility(Me.xDiagram, ScrollBarVisibility.Visible)
        End Sub
        ' << raddiagram-howto-display-scroll-block_3-vb
    End Class
End Namespace
