Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.Webcam
    Public Partial Class Events
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Public Class Block1Container
            Public Class MainWindow
                Inherits Window
                Private radWebCam As RadWebCam = New RadWebCam()

                Private Sub InitializeComponent()
                End Sub

                ' >> radwebcam-events-block_1-vb
                Public Sub New()
                    InitializeComponent()
                    AddHandler radWebCam.SnapshotTaken, AddressOf RadWebCam_SnapshotTaken
                End Sub

                Private Sub RadWebCam_SnapshotTaken(sender As Object, e As SnapshotTakenEventArgs)
                    Dim snapshot = e.Snapshot
                    ' here you save the source to a file, in memory, or to show it in the UI
                End Sub
                ' << radwebcam-events-block_1-vb
            End Class
        End Class

        Public Class Block2Container
            Public Class MainWindow
                Inherits Window
                Private radWebCam As RadWebCam = New RadWebCam()

                Private Sub InitializeComponent()
                End Sub

                ' >> radwebcam-events-block_2-vb
                Public Sub New()
                    InitializeComponent()
                    AddHandler radWebCam.CameraError, AddressOf RadWebCam_CameraError
                End Sub

                Private Sub RadWebCam_CameraError(sender As Object, e As CameraErrorEventArgs)
                    If e.Error.ErrorState = CameraErrorState.NoCamera Then
                        e.Error.Message = "Cannot detect a camera device."
                    End If
                End Sub
                ' << radwebcam-events-block_2-vb
            End Class
        End Class

        Public Class Block3Container
            Public Class MainWindow
                Inherits Window
                Private radWebCam As RadWebCam = New RadWebCam()
                Private webCam As RadWebCam = New RadWebCam()

                Private Sub InitializeComponent()
                End Sub

                ' >> radwebcam-events-block_3-vb
                Public Sub New()
                    InitializeComponent()
                    AddHandler radWebCam.RecordingStarted, AddressOf RadWebCam_RecordingStarted
                End Sub

                Private Sub RadWebCam_RecordingStarted(sender As Object, e As RecordingStartedEventArgs)
                    Dim result = MessageBox.Show("The video will be recorded at " & webCam.RecordingFilePath & vbLf & vbCr & "Do you want to start recording?", "Start Video Recording", MessageBoxButton.YesNo, MessageBoxImage.Question)
                    e.Cancel = result <> MessageBoxResult.Yes
                End Sub
                ' << radwebcam-events-block_3-vb
            End Class
        End Class

    End Class
End Namespace
