Imports System.Windows

Namespace WpfApplication.SamplesCS.RibbonView
    Public Partial Class HowToHowtoHideTitle
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radribbonview-how-to-howto-hide-title-block_3-vb
            Me.xRibbonView.TitleBarVisibility = Visibility.Collapsed
            ' << radribbonview-how-to-howto-hide-title-block_3-vb
        End Sub



    End Class
End Namespace
