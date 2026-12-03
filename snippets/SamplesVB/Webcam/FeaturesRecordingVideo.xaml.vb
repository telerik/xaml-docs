Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.IO

Namespace WpfApplication.SamplesCS.Webcam
    Public Partial Class FeaturesRecordingVideo
        Inherits Window
        Private radWebCam As RadWebCam = New RadWebCam()

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block2Wrapper()
            ' >> radwebcam-features-recording-video-block_2-vb
            Dim videoFileName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "video.mp4")

            ' If there is no "video.mp4" file, such file will get created. If the file exists, it will get overridden.
            radWebCam.RecordingFilePath = videoFileName

            radWebCam.StartRecording()
            ' << radwebcam-features-recording-video-block_2-vb
        End Sub

        Private Sub Block3Wrapper()
            ' >> radwebcam-features-recording-video-block_3-vb
            radWebCam.StopRecording()
            ' << radwebcam-features-recording-video-block_3-vb
        End Sub

        Private Sub Block5Wrapper()
            ' >> radwebcam-features-recording-video-block_5-vb
            radWebCam.VideoRecordingElapsedTimeFormat = "ss"
            ' << radwebcam-features-recording-video-block_5-vb
        End Sub

    End Class
End Namespace
