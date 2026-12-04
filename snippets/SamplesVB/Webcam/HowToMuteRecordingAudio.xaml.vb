Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel
Imports Telerik.Windows.MediaFoundation

Namespace WpfApplication.SamplesCS.Webcam
    Public Partial Class HowToMuteRecordingAudio
        Inherits Window
        Private radWebCam As RadWebCam = New RadWebCam()

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radwebcam-how-to-mute-recording-audio-block_2-vb
        Private Sub RadWebcam_Loaded(sender As Object, e As RoutedEventArgs)
            Dim videoDevices As ReadOnlyCollection(Of MediaFoundationDeviceInfo) = RadWebCam.GetVideoCaptureDevices()
            Dim videoFormats = RadWebCam.GetVideoFormats(videoDevices(0))
            radWebCam.Initialize(videoDevices(0), videoFormats(0), Nothing)
            radWebCam.Start()
        End Sub
        ' << radwebcam-how-to-mute-recording-audio-block_2-vb

    End Class
End Namespace
