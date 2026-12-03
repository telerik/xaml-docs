Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.Webcam
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radwebcam-getting-started-block_2-vb
        Private radWebCam As RadWebCam = New RadWebCam()
        ' << radwebcam-getting-started-block_2-vb

        Private Sub Block4Wrapper()
            ' >> radwebcam-getting-started-block_4-vb
            radWebCam.AutoStart = False
            ' << radwebcam-getting-started-block_4-vb
        End Sub

        Private Sub Block5Wrapper()
            ' >> radwebcam-getting-started-block_5-vb
            radWebCam.Stop()
            ' << radwebcam-getting-started-block_5-vb
        End Sub

        Public Class MainWindow
            Inherits Window
            Private radWebCam As RadWebCam = New RadWebCam()

            Private Sub InitializeComponent()
            End Sub

            ' >> radwebcam-getting-started-block_7-vb
            Public Sub New()
                InitializeComponent()

                AddHandler radWebCam.SnapshotTaken, AddressOf RadWebCam_SnapshotTaken
            End Sub

            Private Sub RadWebCam_SnapshotTaken(sender As Object, e As SnapshotTakenEventArgs)
                Dim snapshot = e.Snapshot
                ' here you save the source to a file, in memory, or to show it in the UI
            End Sub
            ' << radwebcam-getting-started-block_7-vb
        End Class

    End Class
End Namespace
