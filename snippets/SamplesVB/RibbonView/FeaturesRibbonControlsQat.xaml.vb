Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows

Namespace WpfApplication.SamplesCS.RibbonView
    Public Partial Class FeaturesRibbonControlsQat
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radribbonview-features-ribbon-controls-qat-block_3-vb
            Me.radRibbonView.QuickAccessToolBar = New QuickAccessToolBar()
            ' << radribbonview-features-ribbon-controls-qat-block_3-vb

            ' >> radribbonview-features-ribbon-controls-qat-block_7-vb
            Me.radRibbonView.QuickAccessToolBarPosition = QuickAccessToolBarPosition.BelowRibbon
            ' << radribbonview-features-ribbon-controls-qat-block_7-vb

            ' >> radribbonview-features-ribbon-controls-qat-block_10-vb
            Me.radRibbonView.QuickAccessToolBarPosition = QuickAccessToolBarPosition.NotHosted
            ' << radribbonview-features-ribbon-controls-qat-block_10-vb
        End Sub



        ' >> radribbonview-features-ribbon-controls-qat-block_13-vb
        Private Sub radRibbonView_ToolBarPositionChanged(sender As Object, e As RadRoutedEventArgs)
            Dim ribbonView As RadRibbonView = TryCast(sender, RadRibbonView)
            Dim newPosition = ribbonView.QuickAccessToolBarPosition
            ' Do some logic here.
        End Sub
        ' << radribbonview-features-ribbon-controls-qat-block_13-vb

    End Class
End Namespace
