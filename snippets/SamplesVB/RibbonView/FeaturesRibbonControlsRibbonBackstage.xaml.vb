Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RibbonView
    Public Partial Class FeaturesRibbonControlsRibbonBackstage
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radribbonview-features-ribbon-controls-ribbon-backstage-block_4-vb
            Me.radRibbonView.Backstage = New RadRibbonBackstage()
            ' << radribbonview-features-ribbon-controls-ribbon-backstage-block_4-vb
        End Sub



    End Class
End Namespace
