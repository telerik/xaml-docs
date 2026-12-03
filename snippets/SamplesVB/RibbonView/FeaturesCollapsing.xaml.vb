Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RibbonView
    Public Partial Class FeaturesCollapsing
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radribbonview-features-collapsing-block_4-vb
        Private Sub radRibbonView_CollapsedChanged(sender As Object, e As Telerik.Windows.RadRoutedEventArgs)
            Dim ribbonView As RadRibbonView = TryCast(sender, RadRibbonView)
            Dim isCollapsed = ribbonView.IsCollapsed
        End Sub
        ' << radribbonview-features-collapsing-block_4-vb

    End Class
End Namespace
