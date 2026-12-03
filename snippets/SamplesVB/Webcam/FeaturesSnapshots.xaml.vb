Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.Webcam
    Public Partial Class FeaturesSnapshots
        Inherits Window
        Private radWebCam As RadWebCam = New RadWebCam()

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block4Wrapper()
            ' >> radwebcam-features-snapshots-block_5-vb
            radWebCam.PreviewSnapshots = False
            ' << radwebcam-features-snapshots-block_5-vb
        End Sub

    End Class
End Namespace
