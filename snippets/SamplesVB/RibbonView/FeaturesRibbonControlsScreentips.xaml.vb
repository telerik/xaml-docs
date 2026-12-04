Imports System
Imports System.Windows
Imports System.Windows.Media.Imaging
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.RibbonView
    Public Partial Class FeaturesRibbonControlsScreentips
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radribbonview-features-ribbon-controls-screentips-block_3-vb
            ScreenTip.SetTitle(Me.radRibbonGroupClipboard, "Clipboard")
            ' << radribbonview-features-ribbon-controls-screentips-block_3-vb

            ' >> radribbonview-features-ribbon-controls-screentips-block_6-vb
            ScreenTip.SetTitle(Me.radRibbonGroupClipboard, "Clipboard")
            ScreenTip.SetDescription(Me.radRibbonGroupClipboard, "Show the Clipboard Task options.")
            ' << radribbonview-features-ribbon-controls-screentips-block_6-vb

            ' >> radribbonview-features-ribbon-controls-screentips-block_9-vb
            ScreenTip.SetTitle(Me.radRibbonGroupClipboard, "Clipboard")
            ScreenTip.SetDescription(Me.radRibbonGroupClipboard, "Show the Clipboard Task options.")
            Call ScreenTip.SetIcon(Me.radRibbonGroupClipboard, New BitmapImage(New Uri("Images/IconMSOffice/ClipboardScreenTipIcon.png", UriKind.Relative)))
            ' << radribbonview-features-ribbon-controls-screentips-block_9-vb

            ' >> radribbonview-features-ribbon-controls-screentips-block_12-vb
            ScreenTip.SetTitle(Me.radRibbonGroupClipboard, "Clipboard")
            ScreenTip.SetInitialShowDelay(Me.radRibbonGroupClipboard, 3000)
            ScreenTip.SetBetweenShowDelay(Me.radRibbonGroupClipboard, 1000)
            ' << radribbonview-features-ribbon-controls-screentips-block_12-vb
        End Sub



    End Class
End Namespace
