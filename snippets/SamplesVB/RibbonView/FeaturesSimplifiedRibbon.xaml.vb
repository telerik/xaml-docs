Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RibbonView
    Public Partial Class FeaturesSimplifiedRibbon
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radribbonview-features-simplified-ribbon-block_4-vb
            Me.ribbonView.LayoutMode = RibbonLayout.Simplified

            ' or

            RibbonCommands.ToggleLayoutModeCommand.Execute(Nothing, Me.ribbonView)
            ' << radribbonview-features-simplified-ribbon-block_4-vb
        End Sub



    End Class
End Namespace
