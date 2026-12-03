Imports System.Windows
Imports Telerik.Windows.Controls.RadialMenu

Namespace WpfApplication.SamplesCS.RadialMenu
    Public Partial Class HowToHowtoCustomizeTooltip
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radradialmenu-how-to-howto-customize-tooltip-block_5-vb
        Private Sub RadRadialMenu_PreviewToolTipOpen(sender As Object, e As MenuToolTipEventArgs)
            e.Placement = Controls.Primitives.PlacementMode.Left
        End Sub
        ' << radradialmenu-how-to-howto-customize-tooltip-block_5-vb

    End Class
End Namespace
