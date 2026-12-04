Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.ToolTipCode
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block2Wrapper()
            ' >> radtooltip-getting-started-block_3-vb
            RadToolTipService.SetToolTipContent(Me.ellipse, "RadToolTip enables you to specify&#x0a;tooltips on various UI controls.")
            RadToolTipService.SetPlacement(Me.ellipse, Controls.Primitives.PlacementMode.Center)
            ' << radtooltip-getting-started-block_3-vb
        End Sub

    End Class
End Namespace
