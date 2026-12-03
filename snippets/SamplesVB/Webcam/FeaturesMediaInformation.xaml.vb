Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel
Imports Telerik.Windows.MediaFoundation

Namespace WpfApplication.SamplesCS.Webcam
    Public Partial Class FeaturesMediaInformation
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block1Wrapper()
            ' >> radwebcam-features-media-information-block_1-vb
            Dim recordingDevices As ReadOnlyCollection(Of MediaFoundationDeviceInfo) = RadWebCam.GetAudioCaptureDevices()
            ' << radwebcam-features-media-information-block_1-vb
        End Sub

        Private Sub Block2Wrapper()
            ' >> radwebcam-features-media-information-block_2-vb
            Dim videoDevices As ReadOnlyCollection(Of MediaFoundationDeviceInfo) = RadWebCam.GetVideoCaptureDevices()
            ' << radwebcam-features-media-information-block_2-vb
        End Sub

        Private Sub Block3Wrapper()
            ' >> radwebcam-features-media-information-block_3-vb
            Dim videoDevices As ReadOnlyCollection(Of MediaFoundationDeviceInfo) = RadWebCam.GetVideoCaptureDevices()
            Dim videoFormats = RadWebCam.GetVideoFormats(videoDevices(0))
            ' << radwebcam-features-media-information-block_3-vb
        End Sub

    End Class
End Namespace
