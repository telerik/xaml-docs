Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows

Namespace WpfApplication.SamplesCS.RibbonView
    Public Partial Class FeaturesRibbonControlsApplicationmenu
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radribbonview-features-ribbon-controls-applicationmenu-block_3-vb
            Me.radRibbonView.ApplicationMenu = New ApplicationMenu()
            ' << radribbonview-features-ribbon-controls-applicationmenu-block_3-vb
        End Sub



        ' >> radribbonview-features-ribbon-controls-applicationmenu-block_9-vb
        Private Sub RadRibbonView_ApplicationButtonDoubleClick(sender As Object, e As RadRoutedEventArgs)
            Dim ribbonView As RadRibbonView = TryCast(sender, RadRibbonView)
            ' Do some custom logic here.
        End Sub
        ' << radribbonview-features-ribbon-controls-applicationmenu-block_9-vb
        Private Sub RibbonApplicationMenuItem_Hover(sender As Object, e As RadRoutedEventArgs)

        End Sub
    End Class
End Namespace
