Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RibbonView
    Public Partial Class FeaturesRibbonControlsRibbonWindowWpf
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radribbonview-features-ribbon-controls-ribbon-window-wpf-block_3-vb
        Public Partial Class MainWindow
            Inherits RadRibbonWindow
            ' code
        End Class
        ' << radribbonview-features-ribbon-controls-ribbon-window-wpf-block_3-vb



    End Class
    ' >> radribbonview-features-ribbon-controls-ribbon-window-wpf-block_7-vb
    Public Partial Class MainWindow
        Inherits RadRibbonWindow
        Shared Sub New()
            IsWindowsThemeEnabled = False
        End Sub
        Public Sub New()
            'code 
        End Sub
    End Class
    ' << radribbonview-features-ribbon-controls-ribbon-window-wpf-block_7-vb
End Namespace
