Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.Webcam
    Public Partial Class FeaturesFlipVideo
        Inherits Window
        Private radWebCam As RadWebCam = New RadWebCam()

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block2Wrapper()
            ' >> radwebcam-features-flip-video-block_2-vb
            radWebCam.FlipVertically = True
            radWebCam.FlipHorizontally = True
            ' << radwebcam-features-flip-video-block_2-vb
        End Sub

    End Class
End Namespace
