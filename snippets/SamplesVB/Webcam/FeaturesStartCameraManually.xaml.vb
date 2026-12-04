Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel
Imports Telerik.Windows.MediaFoundation

Namespace WpfApplication.SamplesCS.Webcam
    Public Partial Class FeaturesStartCameraManually
        Inherits Window
        Private radWebCam As RadWebCam = New RadWebCam()

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block2Wrapper()
            ' >> radwebcam-features-start-camera-manually-block_2-vb
            radWebCam.Start()
            ' << radwebcam-features-start-camera-manually-block_2-vb
        End Sub

        Private Sub Block3Wrapper()
            ' >> radwebcam-features-start-camera-manually-block_3-vb
            Dim videoDevices As ReadOnlyCollection(Of MediaFoundationDeviceInfo) = RadWebCam.GetVideoCaptureDevices()
            Dim videoFormats = RadWebCam.GetVideoFormats(videoDevices(0))
            radWebCam.Initialize(videoDevices(0), videoFormats(0))
            radWebCam.Start()
            ' << radwebcam-features-start-camera-manually-block_3-vb
        End Sub

        Private Sub Block4Wrapper()
            ' >> radwebcam-features-start-camera-manually-block_4-vb
            Dim videoDevices As ReadOnlyCollection(Of MediaFoundationDeviceInfo) = RadWebCam.GetVideoCaptureDevices()
            Dim videoFormats = RadWebCam.GetVideoFormats(videoDevices(0))
            Dim recordingDevices As ReadOnlyCollection(Of MediaFoundationDeviceInfo) = RadWebCam.GetAudioCaptureDevices()
            radWebCam.Initialize(videoDevices(0), videoFormats(0), recordingDevices(0))
            radWebCam.Start()
            ' << radwebcam-features-start-camera-manually-block_4-vb
        End Sub

        Private Sub Block5Wrapper()
            ' >> radwebcam-features-start-camera-manually-block_5-vb
            radWebCam.Stop()
            ' << radwebcam-features-start-camera-manually-block_5-vb
        End Sub

        Private Sub Block6Wrapper()
            ' >> radwebcam-features-start-camera-manually-block_6-vb
            radWebCam.ShutDown()
            ' << radwebcam-features-start-camera-manually-block_6-vb
        End Sub

    End Class
End Namespace
